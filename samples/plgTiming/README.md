# Exir Online Booking Web Service

How to connect your own appointment-booking system to the **Exir** medical software (`plgTiming` plugin, adapter `StandardExir`).

## Overview

The service lets Exir fetch a doctor's appointments from your booking system and show them in the **Appointment Booking** tab. All you need is one URL on your server that returns the appointments of a requested date range as JSON. Exir calls this URL when the user syncs.

Key properties:

- **One-way.** Exir only reads appointments; it never sends data back to your service. Booking, editing and cancelling stay in your system.
- **HTTP `GET`** with credentials in the `X-USERNAME` / `X-PASSWORD` headers.
- **Jalali (Shamsi) dates** in the format `YYYY/MM/DD HH:mm`.
- **Always valid JSON** (UTF-8), even when there are no appointments.

Flow:

1. The doctor or secretary registers the service URL, username and password in the Exir Timing settings.
2. On sync, Exir requests a window of several days around the date selected in the calendar.
3. Your service returns the appointments of that window in the format described here.
4. Exir matches appointments by `id` and shows them in the appointment grid.

## 1. Service URL

The URL must contain the two placeholders `{0}` and `{1}`. On every call Exir replaces `{0}` with the start of the range and `{1}` with the end of the range, then calls the URL with `GET`.

```text
https://yourdomain.com/turnsList/?fromTime={0}&toTime={1}
```

| Placeholder | Query parameter | Value sent | Example |
|---|---|---|---|
| `{0}` | `fromTime` | Jalali start date followed by `00:00` | `1405/09/28 00:00` |
| `{1}` | `toTime` | Jalali end date followed by `23:59` | `1405/10/12 23:59` |

The space between date and time is sent URL-encoded as `%20`. Full request:

```text
https://yourdomain.com/turnsList/?fromTime=1405/09/28%2000:00&toTime=1405/10/12%2023:59
```

The same request with cURL:

```bash
curl --get "https://yourdomain.com/turnsList/" \
     --data-urlencode "fromTime=1405/09/28 00:00" \
     --data-urlencode "toTime=1405/10/12 23:59" \
     -H "X-USERNAME: doctor" \
     -H "X-PASSWORD: secret" \
     -H "Content-Type: application/json"
```

> If your URL has a different shape, change the template freely and just keep both placeholders, for example
> `https://yourdomain.com/api/exir.php?from={0}&to={1}`.

## 2. Authentication

| Header | Example | Description |
|---|---|---|
| `X-USERNAME` | `doctor` | Username of the doctor or secretary |
| `X-PASSWORD` | `secret` | Password of that username |
| `Content-Type` | `application/json` | Content type of the request |

These values are stored per doctor in the Exir Timing settings and sent with every request. Compare them in your service and return HTTP `401` on mismatch. Because the password travels with every request, serve the endpoint over **HTTPS**.

## 3. Requested date range

Exir always asks for a window of several days: *N* days before and *M* days after the date selected in the calendar. Both numbers are stored in each doctor's settings (defaults: 7 and 14 days). Return every appointment whose `turnTime` lies inside the requested range, boundaries included.

| Selected day | Range start (7 days before) | Range end (14 days after) |
|---|---|---|
| `1405/10/05` | `1405/09/28 00:00` | `1405/10/19 23:59` |

## 4. Response

The response is a JSON object whose `response` array holds the appointments. The `error` key is optional and is currently not used by Exir.

| Field | Required | Shown in Exir as | Description |
|---|---|---|---|
| `id` | Required | — | Unique, permanent appointment id in your system. Exir identifies appointments by this value; it must never change for an appointment and never be reused. |
| `type` | Required | Status | Appointment status: `reserve`, `approved` or `delete` (see section 5). |
| `fname` | Recommended | First name | Patient first name. |
| `lname` | Recommended | Last name | Patient last name. |
| `mobile` | Recommended | Mobile | Patient mobile number; used to find the patient file. |
| `codeMelli` | Optional | National ID | Patient national ID; stored when a new patient file is created. |
| `turnTime` | Required | Date and time | Jalali date and time with one space between them: `YYYY/MM/DD HH:mm`. Seconds are optional and ignored. |
| `turnType` | Recommended | Service type | Name of the service or appointment title, for example `ویزیت`. Takes precedence over `turnTitle`. |
| `turnTitle` | Optional | Service type | Fallback for `turnType`; used only when `turnType` is empty. |
| `turnPrice` | Optional | Amount | Price in Toman as text, for example `"500000"`. Treated as the deposit of the services when the appointment is transferred to reception. |
| `doctorName` | Optional | Doctor | Full name of the doctor; compared with the doctors defined in Exir when the appointment is transferred to reception. |
| `customFields` | Optional | Notes | JSON string with extra appointment fields (see section 6). |

Example response:

```json
{
  "response": [
    {
      "id": "2573433",
      "type": "reserve",
      "fname": "First name",
      "lname": "Last name",
      "mobile": "09120000000",
      "codeMelli": "0012345678",
      "turnTime": "1405/10/05 18:00",
      "turnType": "ویزیت",
      "turnTitle": "ویزیت",
      "turnPrice": "500000",
      "doctorName": "Doctor name",
      "customFields": "[{\"key\":\"note\",\"value\":\"First visit\"}]"
    },
    {
      "id": "2573434",
      "type": "delete",
      "fname": "First name",
      "lname": "Last name",
      "mobile": "09130000000",
      "turnTime": "1405/10/05 18:30",
      "turnType": "ویزیت"
    }
  ]
}
```

## 5. Appointment status (`type`)

| `type` value | Status in Exir | Row colour / notes |
|---|---|---|
| `reserve` | Pending | Gold — booked, waiting for the practice to confirm. |
| `approved` (`Approved` also accepted) | Approved | Green — confirmed appointment. |
| `delete` | Cancelled | Brown — cancelled appointment. It is **not** removed from the Exir grid; it stays with the cancelled status. |
| `Pending`, `pending` | Pending | Gold — accepted for compatibility. |
| `Canceled`, `Rejected`, `cancelled`, `rejected` | Cancelled | Brown — accepted for compatibility. |
| Empty or anything else | Normal | No colour. |

> **Important:** when an appointment is cancelled, do not drop it from the response. Keep returning it with `"type": "delete"`. Exir never touches an appointment that is missing from the response, so the appointment would stay visible as active.

For simplicity, `reserve` (active) and `delete` (cancelled) are enough.

## 6. Custom fields (`customFields`)

If your system collects extra information at booking time (patient notes, referral source, payment reference…), send it as a JSON string (an array of objects) in `customFields`. Exir joins the `value` of every item with `" - "` and shows the result in the appointment **Notes** column.

| Key | Description |
|---|---|
| `value` | Field value — the only key Exir uses. |
| `key` | Machine name of the field. |
| `name` | Field label. |
| `type` | Field type (`text`, `textarea`, …). |
| `options` | Field options, if any. |

Raw content of the field for an appointment with two extra fields:

```json
[
  { "key": "visit", "name": "Visit type", "type": "select", "options": "", "value": "First visit" },
  { "key": "note",  "name": "Notes",      "type": "textarea", "options": "", "value": "Follow-up" }
]
```

Inside the response this array must be a **string** (escaped). In PHP, `json_encode` does this. If the string is not valid JSON, only this field is ignored and the rest of the appointment is still imported.

## 7. Processing rules in Exir

- **Matching by `id`.** Each appointment is looked up by `id`. A known `id` updates the existing record; an unknown `id` creates a new appointment.
- **Incomplete items are skipped.** An item without `id` or `turnTime`, or whose `turnTime` has no space between date and time, is not imported.
- **Date and time split.** In `turnTime`, the first part is the date and the second is the time; only `HH:mm` of the time is used.
- **Update only on change.** A record is rewritten only when its date, time or status differs from the stored values. A change that only affects the patient's name, mobile, price or notes is therefore **not** applied.
- **Keys are case-insensitive.** `codeMelli` and `CodeMelli` are the same; field names must otherwise be exactly as in section 4.
- **Empty response.** If the `response` array is missing or empty, nothing changes. The legacy text `No items where found for model` is also treated as an empty response.
- **Errors.** An unsuccessful HTTP status (e.g. `401`, `500`) or invalid JSON aborts the sync with an error message.

## 8. Settings in Exir

Once the service is ready, add a row to the server grid in the Timing settings window:

| Field | Value |
|---|---|
| Server | `StandardExir` |
| URL | `https://yourdomain.com/turnsList/?fromTime={0}&toTime={1}` |
| Username | The username your service expects |
| Password | The password of that username |
| Sync Before | Days before the selected day that are synced |
| Sync After | Days after the selected day that are synced |

Use **Test Server** to check the connection before syncing. It sends the same request for a window around today and shows the raw response of your service; on failure it shows the error message.

## 9. Pre-delivery checklist

- [ ] The service URL contains the placeholders `{0}` and `{1}`.
- [ ] Username and password are read from the `X-USERNAME` and `X-PASSWORD` headers.
- [ ] Every appointment of the requested range is returned, including cancelled ones with `type` = `delete`.
- [ ] `turnTime` is Jalali and formatted `YYYY/MM/DD HH:mm`.
- [ ] Every appointment has a unique, permanent `id`.
- [ ] With no appointments, `{"response":[]}` is returned with HTTP `200`.
- [ ] The response was checked with **Test Server** in Exir.
