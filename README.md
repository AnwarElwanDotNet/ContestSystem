# Contest Registration & Winners Selection System

## 📌 Project Overview

This project is a **contest registration system** built with **ASP.NET Core MVC**. It allows users to submit their information through a public page, while administrators can manage participants and randomly select winners through a secure admin panel.

The system is designed using **clean architecture principles**, with clear separation between **Business Logic (BL)** and **Controllers**, and relies on **Dependency Injection** for better maintainability and testability.

It uses **two database tables** with proper **relationships** and **validation** to ensure data integrity.

---

## 👤 User Features

* Public registration form
* User enters personal data and submits the form
* Server-side and client-side validation applied to all inputs

---

## 🔐 Admin Panel Features

The admin panel contains **two main pages**:

### 1️⃣ Participants Management

* View all registered participants
* Search participants
* Delete participants

### 2️⃣ Winners Management

* Random selection button
* Selects **20 participants randomly**
* Ensures selected participants **do not already exist** in the winners table
* Saves selected participants into the winners table
* Search winners
* Delete winners

---

## ⚙️ Technical Details

* ASP.NET Core MVC
* Entity Framework Core
* Dependency Injection (DI)
* Separation of Concerns (Controller & Business Logic)
* Two database tables with proper **relationships**
* Server-side Validation
* Client-side Validation
* Clean and maintainable architecture

---

## 🧠 Random Selection Logic

* Randomly selects 20 participants
* Checks that selected users are **not already winners**
* Prevents duplicate winners
* Automatically inserts valid winners into the winners table

---

## 📂 Project Structure (Simplified)

```
/Controllers
/BusinessLogic
/Models
/Data
/Views
```

---

## 🚀 How to Run the Project

1. Clone the repository
2. Restore NuGet packages
3. Update the database connection string
4. Apply migrations
5. Run the project

---

## ✅ Validation

* Client-side validation using JavaScript
* Server-side validation using Data Annotations
* Database-level validation and relationships enforced

---

## 📄 License

This project is for learning and demonstration purposes.

---

## ✨ Author

**Anwar**
