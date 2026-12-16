# Task Tracker Angular Frontend

Angular 20 standalone frontend for the Task Tracker .NET API.

## Requirements
- Node.js (use an LTS version compatible with Angular 20)
- npm

## Install and run
```cmd
npm install
```

Open `src/app/services/task.service.ts` and replace the `apiUrl` port with the HTTPS URL shown by your .NET API.

Then run:
```cmd
npm start
```
Open http://localhost:4200

## Build
```cmd
npm run build
```

## API expected
- POST `/api/tasks`
- GET `/api/tasks/{id}`
- GET `/api/tasks?search=&status=&page=1&pageSize=10`
- PUT `/api/tasks/{id}`
- PATCH `/api/tasks/{id}/status`
- DELETE `/api/tasks/{id}`
- GET `/api/tasks/count-by-priority`

The API must enable CORS for `http://localhost:4200`.
