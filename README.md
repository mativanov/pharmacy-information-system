# APOTEKA – Informacioni sistem

# PHARMACY - Information system

## 🇷🇸 Opis projekta

Ovaj repozitorijum sadrži projekat informacionog sistema za apotekarsku ustanovu
koja se sastoji od više prodajnih mesta.

Projekat je realizovan u **tri faze**:

- **Faza 1** – Projektovanje baze podataka  
  (EER dijagram i SQL skripta za Oracle bazu)

- **Faza 2** – Desktop aplikacija  
  Implementirana u **C#**, sa objektno-relacionim mapiranjem pomoću  
  **Fluent NHibernate** i Oracle baze podataka

- **Faza 3** – Backend servis (CRUD / REST API)  
  Implementirane osnovne operacije:
  **GET, POST, PUT, DELETE** nad podacima sistema

Sistem obuhvata evidenciju:
- prodajnih jedinica apoteka,
- zaposlenih i rasporeda rada,
- lekova, proizvođača, distributera i zaliha,
- recepata i realizacije prodaje.

---

## 🇬🇧 Project description

This repository contains an information system project for a pharmacy institution
consisting of multiple sales locations.

The project is implemented in **three phases**:

- **Phase 1** – Database design  
  (EER diagram and SQL script for Oracle database)

- **Phase 2** – Desktop application  
  Developed in **C#**, using **Fluent NHibernate** for object-relational mapping
  and Oracle database access

- **Phase 3** – Backend service (CRUD / REST API)  
  Core operations implemented:
  **GET, POST, PUT, DELETE**

The system manages:
- pharmacy branches,
- employees and work schedules,
- medicines, manufacturers, distributors, and inventory,
- prescriptions and medicine sales.

---

## 🛠 Technologies

- C#
- Oracle Database
- Fluent NHibernate
- SQL
- REST API
- Swagger / OpenAPI

---

## 📁 Repository structure
Apoteka-I deo/ # EER diagram and Oracle SQL scripts
Apoteka-II deo/ # C# desktop application
Apoteka-III deo/ # CRUD / REST API
