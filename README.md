# InventoryManager - HRU Stock Management System

InventoryManager is a modern, web-based stock and asset tracking system developed for the Harran University IT Department. Built with ASP.NET Core, this application provides a secure and efficient way to manage materials, track stock movements, and generate detailed reports.

![Dashboard Screenshot](images/Dashboard.png)

---

## 📋 Key Features

* **Secure User Authentication:** Full user management system built with ASP.NET Core Identity. Includes secure registration, login, and account management functionalities.
* **Dynamic Dashboard:** An interactive dashboard that provides a real-time overview of:
    * Total, working, and faulty stock counts.
    * A list of the most recent user logins.
    * Charts visualizing daily stock transactions and overall inventory status.
* **Comprehensive Material Management:** Full CRUD (Create, Read, Update, Delete) operations for managing inventory items.
* **Instant Stock Transactions:** A smooth, AJAX-powered interface for logging stock entries, dispatches, and faulty items without page reloads, featuring real-time updates and success notifications.
* **Personnel Management:** A dedicated module for administrators to list, create, edit, and delete user accounts.
* **Advanced Reporting:** A powerful reporting page with dynamic filters for material, personnel, action type, and date range.
* **Data Export:** Functionality to export any filtered report to both **PDF** and **Excel** formats for documentation and analysis.
* **Modern & Responsive UI:** A clean and user-friendly interface built with the AdminLTE template, ensuring a great experience on both desktop and mobile devices.

---

## 🛠️ Built With

This project was built using a modern .NET technology stack:

* **Backend:**
    * ASP.NET Core MVC & Razor Pages
    * C#
* **Database:**
    * Entity Framework Core
    * SQL Server
* **Authentication & Security:**
    * ASP.NET Core Identity
* **Frontend:**
    * HTML, CSS, Bootstrap
    * JavaScript & jQuery
* **UI & UX Libraries:**
    * AdminLTE 3
    * Select2 (for searchable dropdowns)
    * SweetAlert2 (for modern pop-up notifications)
* **Exporting:**
    * **PuppeteerSharp:** For generating professional PDF reports from HTML.
    * **ClosedXML:** For creating rich Excel (.xlsx) files.

---

## 📸 Screenshots

| Login Page                                       | Material List & Transactions                       |
| -------------------------------------------------- | ---------------------------------------------------- |
| ![Login Page](images/Login.png)      | ![Material List](images/MaterialList.png)      |

| Reporting & Filters                              | Personnel Management                               |
| -------------------------------------------------- | ---------------------------------------------------- |
| ![Reporting Page](images/ReportingPage.png) | ![Personnel Management](images/PersonnelManagement.png) |

| Material Manager                              | Password Manager                               |
| -------------------------------------------------- | ---------------------------------------------------- |
| ![Material Manager](images/MaterialManager.png) | ![Password Manager](images/PasswordManager.png) |

| Personal Edit                              | Profile Manager                               |
| -------------------------------------------------- | ---------------------------------------------------- |
| ![Personal Edit](images/PersonalEdit.png) | ![Profile Manager](images/ProfileManager.png) |