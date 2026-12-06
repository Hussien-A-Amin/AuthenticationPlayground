# .NET Authentication Playground

**A Practical Showcase of Modern Authentication & Identity Architectures**

ASP.NET Core Web API · Angular · ASP.NET Core Identity · JWT · OAuth 2.0 · OpenID Connect · Keycloak

---

## Overview

.NET Authentication Playground is a practical engineering project that demonstrates and compares modern authentication and authorization approaches used in real-world web and distributed applications.

The project explores how applications authenticate users, integrate with external identity providers, issue and validate tokens, manage user sessions, and enforce authorization policies.

It focuses on understanding the underlying protocols, HTTP communication, security mechanisms, and architectural decisions rather than simply implementing login functionality.

The solution uses **ASP.NET Core Web API as the primary backend** and **Angular as the main client application**, with additional identity providers and authentication clients to demonstrate different integration patterns.

## Project Objectives

- Understand the differences and relationships between Authentication, Authorization, OAuth 2.0, OpenID Connect, and JWT.
- Implement multiple authentication architectures using ASP.NET Core.
- Integrate external identity providers such as Google and Facebook.
- Understand token issuance, validation, expiration, and renewal.
- Explore ASP.NET Core Identity and external login integration.
- Implement centralized identity management using Keycloak.
- Compare frontend-driven and backend-driven authentication flows.
- Build secure, reusable authentication components.
- Demonstrate authentication and authorization concepts through practical HTTP requests and responses.

---

## Architecture & Authentication Approaches

The project is organized into independent authentication scenarios. Each scenario demonstrates a different approach, its responsibilities, communication flow, and security considerations.

### 1. Local Authentication — ASP.NET Core Identity + JWT

Traditional application-managed authentication using ASP.NET Core Identity.

**Features:**
- User registration and login.
- Password hashing and validation.
- Email confirmation.
- Forgot and reset password.
- Account lockout.
- Role-based authorization.
- Claims-based authorization.
- JWT access token generation.
- Refresh token rotation.
- Session and device management.
- Token revocation.

**Technologies:**
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication

### 2. External Authentication — Frontend Token Flow

Authentication through external identity providers, where the frontend communicates directly with the provider.

**Google Authentication:**
- Google Identity Services integration.
- Google Sign-In from Angular.
- Receiving Google ID Tokens.
- Sending external tokens to ASP.NET Core API.
- Server-side token signature and claims validation.
- External user identification and account linking.
- Application-specific JWT issuance.

**Facebook Authentication:**
- Facebook Login integration.
- Receiving Facebook access tokens.
- Server-side token validation using Facebook's supported verification mechanisms.
- External user identification.
- Application-specific JWT issuance.

**Key Concept:**

External identity providers authenticate users, while the backend remains responsible for issuing application-specific tokens and managing application authorization.

### 3. OAuth 2.0 Authorization Code Flow with PKCE

A practical implementation of the Authorization Code Flow for public clients.

**Features:**
- Authorization Code Flow.
- Proof Key for Code Exchange (PKCE).
- Code Verifier and Code Challenge.
- Authorization Endpoint.
- Redirect URI handling.
- Authorization Code Exchange.
- ID Token and Access Token handling.
- State and Nonce validation.
- Token validation and lifecycle.

**Key Concepts:**
- OAuth 2.0
- OpenID Connect
- Public Clients
- PKCE
- Authorization Server
- Identity Provider

### 4. Backend-Driven External Authentication

External authentication initiated and handled by the ASP.NET Core backend.

**Features:**
- ASP.NET Core Authentication Middleware.
- Authentication Challenges.
- External Provider Redirects.
- Callback handling.
- Authorization Code Exchange.
- External Claims extraction.
- ASP.NET Core Identity integration.
- External account linking.
- JWT issuance for API clients.
- Cookie-based authentication for web clients.

**Key Concept:**

The backend manages the external authentication flow, including redirects, callbacks, and communication with the identity provider.

### 5. Centralized Identity Management — Keycloak

Using Keycloak as an independent Identity Provider to centralize authentication and authorization.

**Features:**
- Keycloak realm configuration.
- OpenID Connect integration.
- Authorization Code Flow with PKCE.
- Google as an external identity provider.
- Client registration and configuration.
- Access Token validation in ASP.NET Core.
- Roles and claims integration.
- Multiple clients within a single realm.
- Centralized user and identity management.

**Key Concept:**

Applications delegate authentication to a centralized Identity Provider rather than implementing separate authentication systems for every client.

---

## Technology Stack

| Category | Technologies |
|---|---|
| Backend | ASP.NET Core Web API |
| Frontend | Angular, TypeScript |
| Identity Management | ASP.NET Core Identity |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT Bearer |
| Protocols | OAuth 2.0, OpenID Connect |
| External Providers | Google, Facebook |
| Identity Provider | Keycloak |
| API Documentation | Swagger / OpenAPI |
| API Testing | Postman |
| Testing | xUnit, Integration Testing |
| Architecture | Clean Architecture, SOLID |

---

## Security Implementation

Security is a core part of the project, not an additional feature.

The implementation explores the following security mechanisms:

### Token Security
- JWT signature validation.
- Issuer validation.
- Audience validation.
- Token expiration validation.
- Secure signing key management.
- Refresh token rotation.
- Refresh token reuse detection.
- Token revocation.

### External Identity Security
- External token signature validation.
- Issuer and audience verification where applicable.
- Expiration validation.
- Provider-specific token verification.
- Secure external account linking.
- Verified email handling.

### API Security
- Authentication and authorization middleware.
- Role-based access control (RBAC).
- Policy-based authorization.
- Claims-based authorization.
- Rate limiting.
- Secure configuration management.
- Protection against unauthorized access.

### Session Management
- Multiple active sessions per user.
- Session identification.
- Refresh token storage and validation.
- Session revocation.
- Device and session management.

---

## Project Structure

```text
DotNet-Authentication-Playground/
│
├── src/
│   ├── Authentication.Api/
│   ├── Authentication.Application/
│   ├── Authentication.Domain/
│   ├── Authentication.Infrastructure/
│   └── Authentication.Angular/
│
├── samples/
│   ├── 01-Local-JWT/
│   ├── 02-Google-Identity-Services/
│   ├── 03-OAuth-PKCE/
│   ├── 04-Backend-External-Login/
│   └── 05-Keycloak-OIDC/
│
├── docs/
│   ├── architecture/
│   ├── authentication-flows/
│   ├── sequence-diagrams/
│   └── security/
│
├── postman/
│   └── Authentication-Playground.postman_collection.json
│
└── README.md
```

---

## Authentication Flow Comparison

| Approach | Authentication Handler | Application Token Issuer |
|---|---|---|
| Local Authentication | ASP.NET Core Identity | ASP.NET Core API |
| Google Identity Services | Google | ASP.NET Core API |
| Facebook Login | Facebook | ASP.NET Core API |
| Authorization Code + PKCE | OpenID Provider | Configurable: Provider or API |
| Backend External Login | ASP.NET Core Middleware + Provider | ASP.NET Core API |
| Keycloak | Keycloak | Keycloak |

Note: OAuth 2.0 is an authorization framework, while OpenID Connect adds an identity layer. The project demonstrates both and explains their different responsibilities.

---

## Practical Learning & Documentation

Each authentication approach includes practical documentation to explain what happens behind the scenes.

The documentation aims to cover:

- Authentication architecture diagrams.
- Sequence diagrams.
- HTTP request and response examples.
- Authorization and token endpoints.
- Token structure and claims.
- Provider integration.
- Backend validation.
- Security considerations.
- Implementation decisions.
- Postman testing examples.

The goal is to understand not only how to implement an authentication mechanism, but also how it works internally and when to choose it.

---

## Implementation Roadmap

The project is developed incrementally through the following stages:

- [ ] Phase 1: Local Authentication with ASP.NET Core Identity and JWT.
- [ ] Phase 2: Google Identity Services Integration.
- [ ] Phase 3: Facebook Login Integration.
- [ ] Phase 4: OAuth 2.0 Authorization Code Flow with PKCE.
- [ ] Phase 5: Backend-Driven External Authentication.
- [ ] Phase 6: Keycloak and OpenID Connect Integration.
- [ ] Phase 7: Advanced Authorization and Session Management.
- [ ] Phase 8: Integration Testing and Security Testing.
- [ ] Phase 9: Architecture Documentation and Postman Collection.

---

## Why This Project?

Authentication is a fundamental part of backend engineering, especially in modern applications that support multiple clients, external identity providers, and distributed systems.

This project demonstrates practical knowledge of identity management, authentication protocols, token-based security, and authorization architecture using the .NET ecosystem.

It is designed as a technical portfolio project and a practical reference for understanding modern authentication approaches in ASP.NET Core applications.

---

## Author

**Hussien Ahmed Amin**

.NET Backend Developer

- GitHub: [Hussien-A-Amin](https://github.com/Hussien-A-Amin)
- LinkedIn: [Hussien Ahmed Amin](https://www.linkedin.com/in/hussien-ahmed-amin-a7b23731/)

