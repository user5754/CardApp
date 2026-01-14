# CardApp

CardApp is a lightweight .NET 9 Web API for managing credit cards, purchases, and currency conversion. It uses LiteDB for local storage, minimal APIs for clean endpoint definitions, and a modular architecture.

The project includes a full suite of unit tests using xUnit and Moq.

## Author 
**Brian Pearce | 0401 039 989**

## Features

* Create and manage credit cards
* Record purchases against a card
* Calculate available balance
* Convert purchase amounts from USD to a target country’s currency

## Tech Stack

* .NET 9
* LiteDB (embedded NoSQL database)
* Minimal APIs
* xUnit (unit testing)
* Moq (mocking)
* ILogger<T> (structured logging)

## Running the Application

From the project root execute: ```dotnet run```

The API will start on the configured Kestrel port (typically http://localhost:5000 or https://localhost:7000).

You can test endpoints using:
* Postman
* curl

## Endpoints Overview
### Cards

| Method | Endpoint                                        | Description            |
| ------ | ----------------------------------------------- | ---------------------- |
| POST   | /cards                                          | Create a new card      |
| GET    | /cards/{cardNumber}/balance[?country={country}] | Get card balance       |

<details>
<summary>Create card</summary>

**Request**

POST 
```/cards```

```json 
{
    "cardNumber": "1234567890123456",
    "creditLimit": 1000
}
```

**Response**
```json 
{
  "cardNumber": "1234567890123456",
  "creditLimit": 1000
}
```
</details>

<details>
<summary>Get card balance</summary>

**Request**

GET 
```/cards/{cardNumber}/balance```

**Response**
```json
{
  "cardNumber": "1234567890123456",
  "creditLimitUsd": 1000,
  "totalPurchasesUsd": 150,
  "availableBalanceUsd": 850,
  "currencyDesc": "USD",
  "exchangeRateUsed": null,
  "availableBalanceConverted": null
}
```

GET
```/cards/{cardNumber}/balance?country=Australia```

**Response**
```json 
{
  "cardNumber": "1234567890123456",
  "creditLimitUsd": 1000,
  "totalPurchasesUsd": 150,
  "availableBalanceUsd": 850,
  "currencyDesc": "Australia-Dollar",
  "exchangeRateUsed": 0.9,
  "availableBalanceConverted": 765
}
```
</details>


### Purchases

| Method | Endpoint                            | Description                                                    |
| ------ | ----------------------------------- | -------------------------------------------------------------- |
| POST   | /purchases	                       | Create a purchase                                              |
| GET	 | /purchases/{cardNumber}	           | Get all purchase details for supplied card in defauly currency |
| GET	 | /purchases/{id}[?country={country}] | Convert purchase amount to currency of supplied country        |

<details>
<summary>Create a purchase</summary>

**Request**

POST
```/purchases```

```json
{
  "cardNumber": "1234567890123456",
  "description": "Coffee shop purchase",
  "transactionDate": "2024-12-01T10:30:00Z",
  "amount": 15.50
}
```
</details>


<details>
<summary>Get purchases by card</summary>

**Request**

GET
```/purchases/{cardNumber}```

**Response**

```json
[
  {
    "id":"d115ad64-e2a6-4092-ba73-8ea288b9f8b9",
    "description":"Coffee shop purchase",
    "transactionDate":"2024-12-01T11:00:00+11:00",
    "originalAmountUsd":15.50
  }
]
```
</details>

<details>
<summary>Convert purchase </summary>

**Request**

GET 
```/purchases/{id}```

**Response**
```json
{
  "cardNumber":"1234567890123456",
  "creditLimitUsd":1500.00,
  "totalPurchasesUsd":15.50,
  "availableBalanceUsd":1484.50,
  "currencyDesc":"USD",
  "exchangeRateUsed":null,
  "availableBalanceConverted":null
}
```

GET
```/purchases/{id}?country=Australia```

**Response**
```json 
{
  "cardNumber":"1234567890123456",
  "creditLimitUsd":1500.00,
  "totalPurchasesUsd":15.50,
  "availableBalanceUsd":1484.50,
  "currencyDesc":"Australia-Dollar",
  "exchangeRateUsed":1.495,
  "availableBalanceConverted":2219.33
}
```
</details>

## Logging

Currently CardApp uses the built‑in ASP.NET Core logging system and only logs to the console.
Future enhancments would include adding a richer logging framework.