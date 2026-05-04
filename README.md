# CalculatorTest

A simple calculator implementing the `ISimpleCalculator` interface, exposed through a .NET 10 Web API and consumed by an Angular 18 single-page app.

## Solution structure

```
CalculatorTest/
├── CalculatorTest.Services/          Class library — interface + implementation
├── CalculatorTest.Services.Tests/    xUnit unit tests for SimpleCalculator
├── CalculatorTest.API/               ASP.NET Core Web API exposing the calculator
├── CalculatorTest.API.Tests/         xUnit unit tests for the controller
└── CalculatorTest.UI/                Angular 18 web app
```

## Tech stack

- **.NET 10** with ASP.NET Core minimal hosting
- **xUnit** for unit testing (13 tests covering happy paths, edge cases, overflow)
- **Angular 18** standalone components
- **Bootstrap 5** for the modal and responsive layout

## Running locally

### Prerequisites
- .NET 10 SDK
- Node.js 20+ and npm
- Angular CLI 18+ (`npm install -g @angular/cli`)

### Backend
```
cd CalculatorTest.API
dotnet run --launch-profile http
```
API listens on `http://localhost:5279`. Swagger/OpenAPI is at `/openapi/v1.json`.

### Frontend
```
cd CalculatorTest.UI
npm install
ng serve --open
```
UI runs at `http://localhost:4200` and calls the API above.

## Running tests

From the solution root:
```
dotnet test
```
Runs all 13 tests across the two test projects.

## Assumptions and design decisions

- **Overflow handling.** The interface returns `int`, so the implementation cannot widen the result. Arithmetic is wrapped in `checked()`, so overflow throws `OverflowException` rather than silently wrapping. Two unit tests pin this behaviour. A production API layer would translate this exception into a `400 Bad Request`.
- **DI lifetime.** `SimpleCalculator` is registered as a singleton — it is stateless, so there is no thread-safety concern, and a per-request instance would be wasted allocation.
- **HTTPS in dev.** The Angular client targets the API's HTTP endpoint to avoid local dev-cert friction. The HTTPS launch profile remains configured; in production the API would be served over HTTPS behind a reverse proxy and the Angular service URL updated accordingly.
- **CORS.** Restricted to the Angular dev origin (`http://localhost:4200`). Production would whitelist the deployed UI's URL only.
- **Forms.** Template-driven (`ngModel`) rather than Reactive Forms — appropriate complexity for two integer inputs.
- **Modal.** Uses Bootstrap's modal CSS classes; show/hide handled by Angular's `*ngIf` (no Bootstrap JS dependency).
