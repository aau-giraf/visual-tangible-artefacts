# Endpoints

> API specification aligned with the provided ER diagram.

## Conventions

- All request and response bodies use JSON unless otherwise noted.
- `204 No Content` responses have no response body.
- IDs are integers.
- Endpoints are desinged with RESTful API´s in mind

# Users

## Get the current user

`GET /users/{id}`

### Request body

None.

### Response — `200 OK`

```json
{
  "id": 0,
  "username": "string",
  "email": "user@example.com",
  "first_name": "string",
  "last_name": "string",
  "role": "teacher"
}
```

---

## Login for a user

### Request body

```json
{
  "username": "string",
  "password": "string"
}
```

### Response - `200 ok`

```json
{
  "firstname": "string",
  "lastname": "string",
  "username": "string"
}

```

---

## Register a user

`POST /users/auth/register`

### Request body

```json
{
  "username": "string",
  "password": "string",
  "email": "user@example.com",
  "first_name": "string",
  "last_name": "string",
  "role": "parent"
}
```

---

## Update the current user

`PATCH /users/{id}`

### Request body

All fields are optional.

```json
{
  "first_name": "string",
  "last_name": "string",
  "email": "user@example.com",
  "username": "string"
}
```

### Response — `200 OK`

```json
{
  "id": 0,
  "username": "string",
  "email": "user@example.com",
  "first_name": "string",
  "last_name": "string",
  "role": "teacher"
}
```

---

## Change password

`PUT /users/{id}/password`

### Request body

```json
{
  "old_password": "string",
  "new_password": "string"
}
```

### Response — `204 No Content`

No response body.

---

## Delete the current user

`DELETE /users/{id}`

### Response — `204 No Content`

No response body.

---

## Get user settings

`GET /users/{id}/settings`

### Response - `200 OK`

```json
{
    "contrast": "boolean",
    "light": "boolean",
    "dark": "boolean",
    "language": "string",
    "Sound": "boolean",
    "sentenceBar": "boolean"
}
```

---

## Update user settings

`PATCH /users/{id}/settings`

### Request body

All fields are optional.

```json
{
    "contrast": "boolean",
    "light": "boolean",
    "dark": "boolean",
    "language": "string",
    "Sound": "boolean",
    "sentenceBar": "boolean"
}
```

### Response — `204 No Content`

No response body.

---

# Board

## Get a board for a user

`GET /users/{id}/boards/{id}`

### Response - `200 OK`

```json
{
    "ImageID": "int",
    "posX": "float",
    "posY": "float",
    "gridX": "int",
    "gridY": "int"
}
```
---

## Get all boards for the user

`GET /users/{id}/boards`

### Response - `200 OK`

```json
{
    "ID": "int",
    "name": "string"
}
```

---

## New board made

`POST /users/{id}/board`

### Request body

```json
{
    "name": "string"
}
```

### Response - `204 No Content`

---

# Artefacts

## Get an artefact for a board

`GET /users/{id}/boards/{id}/images/{id}`

### Response - `200 OK`


```json
{
  "name": "string",
  "path": "string",
  "useCount": "int"
}
```

---

## Get all artefacts for a board

`GET /users/{id}/boards/{id}/images`

## Response - `200 OK`

```json
{
  "name": "string",
  "path": "string",
  "useCount": "int"
}
```

---


# Artefact Board


## Get an artefact's placement on a board

`GET /users/{userId}/boards/{boardId}/images/{imageId}/placement`

### Response - `200 OK`

```json
{
  "boardId": "int",
  "artefactId": "int",
  "posX": "float",
  "posY": "float",
  "gridX": "int",
  "gridY": "int"
}
```

### Response - `404 Not Found`

---

## Add an artefact to a board

`POST /users/{userId}/boards/{boardId}/images`

### Request body

```json
{
  "artefactId": "int"
}
```

### Response - `200 OK` (or `201 Created`)

### Response - `409 Conflict`

The artefact is already on the board.

---

## Update the position of an artefact on a board

`PATCH /users/{userId}/boards/{boardId}/images/{imageId}/position`

### Request body

```json
{
  "posX": "float",
  "posY": "float"
}
```

### Response - `200 OK`

### Response - `404 Not Found`

---

## Update the grid placement of an artefact on a board

`PATCH /users/{userId}/boards/{boardId}/images/{imageId}/grid`

### Request body

```json
{
  "gridX": "int",
  "gridY": "int"
}
```

### Response - `200 OK`

### Response - `404 Not Found`

---

## Remove an artefact from a board

`DELETE /users/{userId}/boards/{boardId}/images/{imageId}`

### Response - `200 OK`

---

# Text-to-speech
# ttsId is GUID

## Request speech for a text

`POST /ai/tts`
```json
{
  "text": "string",
  "ttsId": "3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34",
  "originApp": "vta",
  "lang": "da"
}
```

### Response — `202 Accepted`

```json
{
  "ttsId": "3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34"
}
```

---

## Get the generated audio

`GET /ai/tts/{ttsId}`

### Response — `200 OK`

Body is `audio/wav` (binary, not JSON).

### Response — `404 Not Found`

The audio has not been generated yet, or the id is unknown. The frontend should retry.

---

## Receive generated audio (internal, AI API only)

`POST /ai/tts/receive`


### Response - `404 Not Found`
```json
{
  "text": "string",
  "ttsId": "3f2b8c1e-5a4d-4e7b-9c1a-2d6e8f0a1b34",
  "audio": "base64-encoded WAV"
}
```

### Response — `202 Accepted`

### Response — `400 Bad Request`

Audio is missing or is not valid base64.
