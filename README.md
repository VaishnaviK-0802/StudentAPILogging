
# Student API Logging

## Module 9 - Logging

### Technologies Used
- C#
- ASP.NET Core Web API
- Serilog
- Serilog Console Sink
- Serilog File Sink

### Features
- Student lookup by ID
- Information logging for successful retrieval
- Warning logging for missing students
- Error logging for unexpected exceptions
- Console and daily rolling file logging

### API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/students/1 | Retrieve student |
| GET | /api/students/99 | Test warning log |
| GET | /api/students/test-error | Test error log |

### Log File Location
logs/student-api-.txt
