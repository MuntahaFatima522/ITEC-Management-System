# ITEC Management System 🎪
A Windows desktop application built in C# as a Database Systems
mid-semester project. It manages the full lifecycle of ITEC
(university tech event) editions — from participant registration
and committee formation to finance tracking and report generation.

## Overview
The system serves four types of users — Admin, Sponsor, Faculty,
and Student — each with a tailored set of features. It handles
everything an ITEC event needs: editions, events, venues,
committees, duties, sponsorships, fees, results, and end-of-event
reports. All data is persisted in a MySQL database with full
CRUD operations across every module.

## User Roles & Features

**Admin**
- Add and manage ITEC editions and their events
- Create committees and assign duties to members
- Add and allocate venues to events
- Track participant fee status and collected income
- Manage sponsorship income and allocate funds to
  committees and vendors
- Add student results and generate event rankings
- Generate full end-of-event business reports

**Student**
- Register as a participant in an ITEC edition
- Participate in events individually or as part of a team
- Create and join teams for team events
- Join committees to assist faculty members
- View, pay, and print fees and results

**Faculty**
- Participate in ITEC events and manage fee payment
- Join admin-created committees
- View and perform assigned committee duties

**Sponsor**
- Register as a sponsor
- Fund events organized by the admin
- Provide vendors for event arrangements

## Business Reports
| Report | Description |
|---|---|
| Event Participants Report | All participants per event with fees and roles |
| Committee Report | Committee members grouped by role |
| Income & Expenses Report | Total income, expenses, and net profit/loss |
| Event Schedule Report | Events mapped to venues, dates, and times |

## How to Run
1. Open the solution `DBS25P196` in **Visual Studio**
2. Set up a **MySQL** database and configure the connection
   in `DatabaseHelper`
3. Build and run — the app launches as a Windows desktop window

> Requires Windows, .NET, and a running MySQL instance.

## Tech Stack
![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=flat&logo=mysql&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=flat&logo=visualstudio&logoColor=white)

## About
Built as a mid-semester project for Database Systems.
The goal was to design and implement a fully normalized relational
database and connect it to a real multi-user desktop application —
demonstrating CRUD operations, role-based access, SQL joins,
and automated business report generation.
