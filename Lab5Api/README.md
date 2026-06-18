# Lab5Api

Simple ASP.NET Core 3.1 Web API for the Android students/exams lab.

## Run

Open `Lab5Api.csproj` in Visual Studio 2019 and start the project.

Default URLs:

- `https://localhost:5001/api/students`
- `https://localhost:5001/api/exams`

## Endpoints

### Students

GET `/api/students`

GET `/api/students/{id}`

POST `/api/students`

```json
{
  "studentNumber": "2023003",
  "firstName": "Petar",
  "lastName": "Petrovic",
  "yearOfAdmission": 2023
}
```

POST `/api/students/{studentId}/passed-exams`

```json
{
  "examId": 3,
  "grade": 8
}
```

### Exams

GET `/api/exams`

GET `/api/exams/{id}`

POST `/api/exams`

```json
{
  "name": "Mobilne aplikacije"
}
```
