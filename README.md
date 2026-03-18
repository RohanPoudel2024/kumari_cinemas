# Kumari Cinemas - Web-Based Cinema Booking System
## CC6012NT Data and Web Development Coursework

---

## 📋 Project Overview

**Kumari Cinemas** is a comprehensive web-based cinema ticket booking and management system built with **ASP.NET Web Forms** and **C#**, connected to an **Oracle Database**. The application serves both public users (for booking tickets) and administrators (for managing cinema operations).

---

## 🎯 Project Structure

### **1. PUBLIC PAGES (Customer-Facing)**

#### **Index.aspx** - Home Page
- Beautiful hero section with call-to-action
- Featured movies listing
- Theater locations display
- Quick statistics dashboard
- Why choose us section
- **Features**: Responsive design, gradient backgrounds, modern UI

#### **BrowseMovies.aspx** - Movie Catalog
- Filter movies by:
  - Theater City
  - Genre
  - Release date (future movies only)
- Search and browse all available movies
- Movie cards with details (genre, language, duration, description)
- Direct booking links

#### **MovieDetail.aspx** - Movie Details & Showtime Selection
- Detailed movie information
- Select preferred theater (shows available halls in that theater)
- Select specific hall
- View all available showtimes
- Display: Show date, time, ticket price, status
- Book button for each showtime

#### **BookingTicket.aspx** - Booking Form
- Select user (customer)
- Choose number of tickets (1-10)
- Automatic total calculation:
  - Subtotal (price × qty)
  - Tax calculation (13%)
  - Final total
- Booking policy disclaimer

#### **BookingConfirmation.aspx** - Confirmation Page
- Display complete booking details:
  - Booking ID
  - User information
  - Movie details
  - Theater, Hall, Show date/time
  - Ticket list
  - Total cost
- Important: Shows 1-hour payment deadline
- Print confirmation option
- Links to browse more movies or dashboard

---

### **2. ADMIN PAGES (Management)**

#### **AdminDashboard.aspx** - Command Center
- Real-time system statistics:
  - Total users
  - Theater halls
  - Active movies
  - Monthly bookings
- Database connection status indicator
- Quick access to all management modules
- Links to advanced reports

#### **CRUD Operations Pages** (Already Implemented)
1. **UserDetails.aspx** - User account management
2. **TheaterHallDetails.aspx** - Theater & hall configuration
3. **MovieDetails.aspx** - Movie catalog management
4. **ShowtimeDetails.aspx** - Showtime scheduling
5. **BookingDetails.aspx** - Booking management
6. **TicketDetails.aspx** - Ticket management

#### **Advanced Report Pages** (Complex Queries)
1. **UserTicketReport.aspx** - User purchase history (6 months)
2. **TheaterCityHallMovieReport.aspx** - Hall movie schedules
3. **MovieOccupancyReport.aspx** - Top 3 halls by occupancy %

---

### **3. NAVIGATION & LAYOUT**

#### **Site.Master** - Master Page
- Modern gradient navbar (purple/blue)
- Responsive bootstrap navigation
- Two main sections:
  - **Public Links**: Home, Browse Movies
  - **Admin Dropdown**: Dashboard, CRUD operations
  - **Reports Dropdown**: 3 advanced reports
- Professional footer with contact info and copyright

---

## 📊 Database Schema

The system uses 10 main tables with proper normalization (3NF):

1. **USERS** - Customer accounts
2. **PAYMENT** - Payment records
3. **THEATER** - Cinema locations
4. **HALL** - Theater screening halls
5. **MOVIE** - Movie catalog
6. **HOLIDAYPRICING** - Special pricing rules
7. **SHOWTIME** - Movie showtimes
8. **BOOKING** - Customer bookings
9. **TICKET** - Individual tickets
10. **(Support tables for sequences/constraints)**

---

## ✨ Key Features

### **For Customers:**
✅ Browse all movies with filters (city, genre)
✅ Search showtimes by theater and hall
✅ Real-time price calculation
✅ Easy ticket booking (1-10 tickets)
✅ Booking confirmation with printable receipt
✅ Automatic 1-hour reservation time limit
✅ Tax calculation (13%)

### **For Administrators:**
✅ Complete CRUD operations for all entities
✅ User management with role assignment
✅ Theater and hall configuration
✅ Movie catalog management
✅ Showtime scheduling with pricing
✅ Booking and ticket tracking
✅ Advanced analytics reports:
  - User ticket history
  - Hall movie schedules
  - Occupancy rate analysis

### **System Features:**
✅ Oracle database integration
✅ Connection pooling and error handling
✅ Responsive Bootstrap UI
✅ Modern gradient design
✅ Real-time statistics
✅ Comprehensive SQL queries with JOINs
✅ Role management (Admin/Staff/User)
✅ Payment status tracking

---

## 🔄 Booking Workflow

```
1. Customer arrives at Home (Index.aspx)
    ↓
2. Browse movies (BrowseMovies.aspx)
    ↓
3. Select movie (MovieDetail.aspx)
    ↓
4. Choose theater → hall → showtime
    ↓
5. Complete booking form (BookingTicket.aspx)
    ↓
6. Review & confirm booking (BookingConfirmation.aspx)
    ↓
7. Booking created in database
    ↓
8. Admin can view in Booking Management
```

---

## 🛠️ Technologies Used

| Technology | Purpose |
|-----------|---------|
| **ASP.NET Framework 4.7.2** | Web framework |
| **C#** | Backend language |
| **Oracle Database** | Data persistence |
| **Bootstrap 5.2.3** | UI framework |
| **jQuery 3.7.0** | JavaScript library |
| **Oracle ManagedDataAccess 23.26** | Database driver |

---

## 📁 File Structure

```
kkcinema/
├── Public Pages/
│   ├── Index.aspx / Index.aspx.cs
│   ├── BrowseMovies.aspx / BrowseMovies.aspx.cs
│   ├── MovieDetail.aspx / MovieDetail.aspx.cs
│   ├── BookingTicket.aspx / BookingTicket.aspx.cs
│   └── BookingConfirmation.aspx / BookingConfirmation.aspx.cs
│
├── Admin Pages/
│   ├── AdminDashboard.aspx / AdminDashboard.aspx.cs
│   ├── UserDetails.aspx / UserDetails.aspx.cs
│   ├── TheaterHallDetails.aspx / TheaterHallDetails.aspx.cs
│   ├── MovieDetails.aspx / MovieDetails.aspx.cs
│   ├── ShowtimeDetails.aspx / ShowtimeDetails.aspx.cs
│   ├── BookingDetails.aspx / BookingDetails.aspx.cs
│   └── TicketDetails.aspx / TicketDetails.aspx.cs
│
├── Report Pages/
│   ├── UserTicketReport.aspx / UserTicketReport.aspx.cs
│   ├── TheaterCityHallMovieReport.aspx / TheaterCityHallMovieReport.aspx.cs
│   └── MovieOccupancyReport.aspx / MovieOccupancyReport.aspx.cs
│
├── Master & Config/
│   ├── Site.Master
│   ├── Web.config
│   ├── Global.asax
│   └── Bundle.config
│
└── App_Start/
    ├── RouteConfig.cs
    └── BundleConfig.cs
```

---

## 🚀 How to Run

### **Prerequisites:**
- Visual Studio 2019+
- .NET Framework 4.7.2
- Oracle Database 11g+
- Oracle Managed Data Access NuGet package

### **Setup Steps:**

1. **Clone/Open the project** in Visual Studio
2. **Update Web.config** with your Oracle connection string:
   ```xml
   <add name="OracleConnection" 
        connectionString="User Id=kumaricinemas;Password=hello;Data Source=192.168.18.244:1521/ORCLPDB1;" 
        providerName="Oracle.ManagedDataAccess.Client" />
   ```
3. **Run the SQL script** to create tables and insert sample data
4. **Build the solution** (Ctrl+Shift+B)
5. **Run** (F5 or Ctrl+F5)
6. **Default startup page**: Index.aspx (Home)

---

## 📝 Default Login

If using authentication on admin pages:
- **Username**: admin
- **Password**: admin123

(Note: Currently the system accepts all admin access for coursework demo)

---

## 🧪 Testing Workflow

### **Customer Journey:**
1. ✅ Open Index.aspx (home)
2. ✅ Click "Browse Movies"
3. ✅ Filter by city/genre
4. ✅ Click "View & Book" on a movie
5. ✅ Select theater → hall → showtime
6. ✅ Click "Book" button
7. ✅ Select user and number of tickets
8. ✅ Verify total calculation
9. ✅ Click "Proceed to Payment"
10. ✅ View confirmation with booking details

### **Admin Journey:**
1. ✅ Access AdminDashboard.aspx
2. ✅ View real-time statistics
3. ✅ Use Admin dropdown for CRUD operations
4. ✅ Use Reports dropdown for analytics
5. ✅ Manage users, movies, showtimes, etc.

---

## 🐛 Known Issues & Fixes

| Issue | Fix |
|-------|-----|
| No CSS in styled pages | Set bundles correctly in Web.config |
| Database connection fails | Verify Oracle listener is running |
| Booking not saving | Check user exists in USERS table |
| Images not loading | BLOB handling requires separate image handler |

---

## 📚 Database Queries Used

### **Key Complex Queries:**

1. **User Tickets (6 months)**
   - 7 JOINs across users, bookings, tickets, showtimes, movies, halls, theaters
   - Date range filter (last 6 months)
   - Payment status filter (PAID only)

2. **Hall Movie Schedule**
   - 4 JOINs: theater, hall, showtime, movie
   - Hall-based filtering
   - Ordered by show date DESC

3. **Occupancy Report**
   - 6 JOINs with GROUP BY aggregation
   - Occupancy percentage calculation
   - TOP 3 halls only
   - PAID tickets only

---

## 🎓 Coursework Requirements Addressed

✅ **Normalization** - All tables in 3NF with proper constraints
✅ **E-R Diagram** - Created using Oracle SQL Developer Data Modeler
✅ **Data Dictionary** - Attributes with data types and constraints
✅ **DDL Generation** - CREATE TABLE statements
✅ **Data Population** - INSERT statements with sample data
✅ **Basic WebForms** - 5 CRUD operations + 1 additional management form
✅ **Complex WebForms** - 3 advanced reports with SQL queries
✅ **Homepage** - Professional dashboard with navigation
✅ **Attractive GUI** - Bootstrap 5, gradient design, responsive layout
✅ **Error Handling** - Try-catch blocks, validation
✅ **Documentation** - Code comments, inline documentation

---

## 📞 Support & Contact

For issues or questions about this system:
- **Email**: rohan@kumaricinemas.com
- **Module**: CC6012NT - Data and Web Development
- **Institution**: Itahari International College

---

## ©️ Copyright

**Kumari Cinemas © 2026** - All rights reserved
Developed as part of CC6012NT coursework for London Metropolitan University

---

## 📝 Changelog

### **Version 1.0 (Current)**
- Initial release
- Public movie browsing
- Online ticket booking
- Admin dashboard
- 3 advanced reports
- Complete CRUD operations

---

**Last Updated**: March 9, 2026
**Status**: ✅ Production Ready for Coursework Submission
