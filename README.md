# Flight Reservation System

A Windows desktop app for booking flights. Customers search for flights, pick a seat and use coupons, while admins manage planes, flights and coupons. The interface is in Turkish.

[Türkçe README](README.tr.md)

## Features

**Customers**

- Register and log in; the username is generated automatically
- Search upcoming flights by origin, destination and date
- Pick a seat on a map that shows business, economy and taken seats
- Apply a coupon, once per customer
- See active and completed reservations, and cancel upcoming ones

**Admins**

- Add, update and delete planes and flights
- Create coupons with a percentage or fixed discount and an expiry date
- View all customers and reservations
- Add other admins

A plane can't be assigned to two flights that depart less than 4 hours apart.

## How prices work

Each flight has a base price, which changes with these rules:

| Rule | Effect |
| --- | --- |
| Weekend departure | +15% |
| June to August | +20% |
| More than 50%, 70% or 90% full | +10%, +30% or +50% |
| Booked more than 90 days ahead | −30% |
| Booked more than 30 days ahead | −10% |
| Less than 7 days left | +35% |
| Less than 3 days left | +50% |
| Business class | 2.5 times the price |

Coupon discounts are applied last.

## Built with

C#, .NET 8, Windows Forms, Entity Framework Core 9 and SQLite

## Made by

[Pınar Erva Gündağ](https://github.com/pnarerva) and [Beyza Nur Ulukuş](https://github.com/beyzanurulukus1)

## Getting started

You need Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/pnarerva/flight-reservation-system.git
cd flight-reservation-system/WinFormsApp1
dotnet run
```

You can also open `UçakRezervasyonSistemi.sln` in Visual Studio 2022 and press F5.

The database is set up on the first run. Log in as an admin with username `admin` and password `1234`, and add a flight with a future date. Then register as a customer to book it.

> This is a learning project. Passwords are stored as plain text, so don't enter real personal data.
