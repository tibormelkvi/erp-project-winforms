# ERP Project - Product & Partner Management System

## 📋 Project Overview
Enterprise Resource Planning (ERP) desktop application built with C# WinForms for managing partners, products, and sales transactions. Features real-time calculations, role-based access control, and comprehensive business reports.

## ✨ Key Features

### 🔐 Authentication & Authorization
- **Admin Role**: Full read/write access to all data
- **Guest Role**: Read-only access for data viewing and reporting
- SQL Server authentication with credential validation

### 📊 Core Functionality
1. **Partner Management**
   - CRUD operations for business partners
   - Address and contact information tracking
   - Tax number validation

2. **Product Catalog**
   - Product master data with pricing
   - VAT rate configuration
   - Inventory tracking

3. **Transaction Processing**
   - Sales transaction (tétel) entry with validation
   - Real-time price calculations:
     - Base price × (1 - discount%) = Discounted price
     - Discounted price × quantity = Net value
     - Net value × (1 + VAT%) = Gross value
   - Business rules enforcement (discount: 0-100%, required fields)

4. **Reports & Analytics**
   - Grouped sales report by partner
   - Subtotals and grand totals
   - Color-coded report formatting

## 🛠️ Technical Stack

- **Framework**: .NET Framework 4.8
- **UI**: Windows Forms
- **Database**: Microsoft SQL Server 2019+
- **Architecture**: Three-tier (Presentation → Business Logic → Data Access)
- **Data Access**: ADO.NET with parameterized queries

## 📁 Project Structure

```
VectorCukraszda/
├── Forms/                      # UI layer (Login, Partner, Product, Transaction, Reports)
├── Database/DbHelper.cs        # Data access layer
├── Program.cs                  # Application entry point
└── Resources/                  # Embedded resources (images, icons)

Adatbázis/
└── VectorCukraszda_Full_Setup.sql  # Automated DB setup with seed data
```

## 🚀 Installation & Setup

### Prerequisites
- Visual Studio 2019/2022
- .NET Framework 4.8 SDK
- Microsoft SQL Server 2019+ / SQL Server Express

### Database Setup

1. Open SQL Server Management Studio (SSMS)
2. Connect to your SQL Server instance
3. Run `Adatbázis/VectorCukraszda_Full_Setup.sql`
   - Auto-creates `ERPProjectDb` database
   - Creates tables with constraints
   - Provisions admin and guest users
   - Populates seed data (5 partners, 5 products, 5 transactions)

### Application Configuration

1. Open `VectorCukraszda/VectorCukraszda.sln` in Visual Studio
2. Restore NuGet packages (MySql.Data, Google.Protobuf, etc.)
3. Update connection string in `App.config` if needed:
   ```xml
   <connectionStrings>
     <add name="DbConnection" 
          connectionString="Server=YOUR_SERVER;Database=ERPProjectDb;User Id=CukraszdaAdmin;Password=AdminPassword123;" />
   </connectionStrings>
   ```
4. Build solution (F6)
5. Run application (F5)

### Default Credentials

**Administrator Access:**
- Username: `CukraszdaAdmin`
- Password: `AdminPassword123`

**Guest Access (Read-Only):**
- Username: `CukraszdaGuest`
- Password: `GuestPassword123`

## 💡 Usage Examples

### Adding a Transaction
1. Login with admin credentials
2. Click "Új tétel" button
3. Fill required fields:
   - Select partner (dropdown)
   - Select product (dropdown)
   - Enter quantity
   - Enter discount (0-100%)
4. System automatically calculates:
   - Discounted unit price
   - Net value
   - Gross value (with VAT)
5. Click "Mentés" to save

### Generating Reports
1. Navigate to "Kimutatás" tab
2. View grouped sales data by partner
3. Report displays:
   - Partner headers
   - Transaction details
   - Partner subtotals
   - Grand total summary

## 🔒 Security Features

- **Parameterized SQL queries**: Protection against SQL injection
- **Role-based access**: Database-level permissions (db_owner vs db_datareader)
- **Input validation**: Client-side business rule enforcement
- **Error handling**: Global exception handlers with error logging

## 📸 Screenshots

### Login Screen
![Login](Media/screenshots/01-login.jpg)

### Transaction Entry (Tétel Szerkesztő)
![Transaction](Media/screenshots/02-tetel-szerkeszto.jpg)

### Partner List (Partner Lista)
![Partner List](Media/screenshots/03-partner-lista.jpg)

### Sales Report (Kimutatás)
![Report](Media/screenshots/04-kimutatas.png)

## 🎯 Development Highlights

- **Code Quality**: Separation of concerns with dedicated data access layer
- **Maintainability**: Consistent naming conventions, comprehensive comments
- **User Experience**: Real-time calculation feedback, input validation with clear error messages
- **Database Design**: Normalized schema with enforced referential integrity

## 🐛 Known Issues & Future Enhancements

- [ ] Add Excel export functionality for reports
- [ ] Implement transaction search/filter
- [ ] Add audit trail for data modifications
- [ ] Migrate to .NET 6+ with Entity Framework Core

## 📄 License

This project was developed as a technical interview assignment.

## 👤 Author

**Melkvi Tibor**
- 🌐 Portfolio: [https://tibormelkvi.github.io/sajat-weboldal/](https://tibormelkvi.github.io/sajat-weboldal/)
- 💼 LinkedIn: [https://www.linkedin.com/in/tibor-melkvi-8732b6303](https://www.linkedin.com/in/tibor-melkvi-8732b6303)
- 🐙 GitHub: [https://github.com/tibormelkvi](https://github.com/tibormelkvi)
- 📧 Email: [tibor.melkvi.szte@gmail.com](mailto:tibor.melkvi.szte@gmail.com)

---

**Built with ❤️ using C# and SQL Server**
