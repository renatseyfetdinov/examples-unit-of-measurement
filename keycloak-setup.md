# Keycloak Setup Guide

This guide explains how to configure Keycloak for the UoM API.

## Prerequisites

- Keycloak running in Docker (via docker-compose)
- Access to Keycloak Admin Console (http://localhost:9090)

## Default Credentials

- **Admin Username**: `admin`
- **Admin Password**: `admin` (change in production!)

## Setup Steps

### 1. Create Realm

1. Log in to Keycloak Admin Console at http://localhost:9090
2. Hover over the realm dropdown (top left, shows "master")
3. Click "Create Realm"
4. Enter realm name: `uom-realm`
5. Click "Create"

### 2. Create Client

1. In the `uom-realm`, go to **Clients** in the left menu
2. Click **Create client**
3. Configure:
   - **Client type**: `OpenID Connect`
   - **Client ID**: `uom-api`
   - Click **Next**
4. Capability config:
   - Enable **Client authentication** (confidential client)
   - Enable **Authorization**
   - Click **Next**
5. Login settings:
   - **Valid redirect URIs**: `http://localhost:5000/*`, `http://localhost:8080/*`
   - **Web origins**: `http://localhost:5000`, `http://localhost:8080`
   - Click **Next**
6. Click **Save**

### 3. Get Client Secret

1. Go to the **Credentials** tab of the `uom-api` client
2. Copy the **Client secret** value
3. Save this for use in docker-compose.yml or environment variables

### 4. Create Roles

1. In the `uom-realm`, go to **Realm roles** in the left menu
2. Click **Create role**
3. Create role: `uom.read`
   - Click **Save**
4. Create role: `uom.write`
   - Click **Save**

### 5. Create Test User (Optional)

1. Go to **Users** in the left menu
2. Click **Create new user**
3. Enter:
   - **Username**: `testuser`
   - **Email**: `test@example.com`
   - Enable **Email verified**
   - Click **Create**
4. Go to **Credentials** tab
5. Set password (temporary password, then set permanent)
6. Go to **Role mapping** tab
7. Click **Assign role**
8. Assign both `uom.read` and `uom.write` roles

### 6. Configure Client Roles

1. Go to **Clients** → `uom-api`
2. Go to **Roles** tab
3. Click **Create role**
4. Create role: `uom.read`
5. Create role: `uom.write`
6. Go to **Service account roles** tab
7. Assign realm roles `uom.read` and `uom.write` to the service account

## Environment Variables

Set these in your docker-compose.yml or environment:

```env
KEYCLOAK_AUTHORITY=http://localhost:9090/realms/uom-realm
KEYCLOAK_AUDIENCE=uom-api
KEYCLOAK_CLIENT_ID=uom-api
KEYCLOAK_CLIENT_SECRET=<your-client-secret>
```

## Obtaining Access Tokens

### Using Client Credentials Flow (Service-to-Service)

```bash
curl -X POST http://localhost:9090/realms/uom-realm/protocol/openid-connect/token \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=client_credentials" \
  -d "client_id=uom-api" \
  -d "client_secret=<your-client-secret>"
```

### Using Password Flow (User Authentication)

```bash
curl -X POST http://localhost:9090/realms/uom-realm/protocol/openid-connect/token \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=password" \
  -d "client_id=uom-api" \
  -d "client_secret=<your-client-secret>" \
  -d "username=testuser" \
  -d "password=<user-password>"
```

The response will contain an `access_token` that can be used in API requests:

```bash
curl -X GET http://localhost:5000/api/uom \
  -H "Authorization: Bearer <access_token>"
```

## Troubleshooting

- **401 Unauthorized**: Check that the token is valid and not expired
- **403 Forbidden**: Verify the user/client has the required roles (`uom.read` or `uom.write`)
- **Invalid token**: Ensure the Keycloak authority URL matches your realm configuration

