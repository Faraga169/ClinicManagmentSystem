# 🚀 Quick Setup - Environment Variables

## Your Current Status

✅ **Development**: Working perfectly with local SQL Server  
✅ **appsettings.Development.json**: Has connection string  
✅ **appsettings.json**: Now empty (production best practice)  
✅ **Build**: Successful  

---

## Run Locally (Right Now)

```bash
cd D:\ITI\ClinicManagementSystem.PL
dotnet run
```

Then: `http://localhost:5000/Guest/Guest/SignUp`

✅ Uses local database automatically  
✅ Sign-up and sign-in working  

---

## Production Setup (When Ready)

### On Your Server

**Step 1**: Open PowerShell as Administrator

```powershell
# Set environment variable
[Environment]::SetEnvironmentVariable(
    "ConnectionStrings__DefaultConnection",
    "Server=YOUR_SERVER;Database=ClinicManagementDB;User Id=sa;Password=YourPassword;Encrypt=True;TrustServerCertificate=True;",
    "Machine"
)
```

**Step 2**: Customize the connection string
- Replace `YOUR_SERVER` with your database server
- Replace `YourPassword` with actual password

**Step 3**: Restart your application

Done! 🎉

---

## Connection String Examples

### Local
```
Server=.;Database=ClinicManagmentDb;Trusted_Connection=True;TrustServerCertificate=True
```

### Network SQL Server
```
Server=192.168.1.100;Database=ClinicManagementDB;User Id=sa;Password=YourPassword;Encrypt=True;TrustServerCertificate=True;
```

### Azure SQL
```
Server=clinic.database.windows.net;Database=ClinicDB;User Id=admin@clinic;Password=YourPassword;Encrypt=True;Connection Timeout=30;
```

### AWS RDS
```
Server=clinic.c1234.us-east-1.rds.amazonaws.com;Database=ClinicDB;User Id=admin;Password=YourPassword;Encrypt=True;
```

---

## Verify It Works

```powershell
# Check if variable is set
Get-ChildItem env: | Where-Object {$_.Name -eq "ConnectionStrings__DefaultConnection"}

# Should show: ClinicManagementSystem__DefaultConnection  <value>
```

---

## File Status

| File | Purpose | Status |
|------|---------|--------|
| appsettings.json | Production base (no secrets) | ✅ Clean |
| appsettings.Development.json | Local development | ✅ Ready |
| Environment Variable | Production secret | ⏳ Set on server |

---

**That's it! Your setup is secure and production-ready.** 🔒

See `PRODUCTION_ENVIRONMENT_SETUP.md` for detailed guide.
