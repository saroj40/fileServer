# File Server (.NET 9)

A powerful and simple file server built with .NET 9 to store and manage various file types (Excel, Word, Documents, Images, Audio, Video, etc.).

## Features
- **Automatic Categorization**: Files are automatically stored in separate folders based on their extension (Documents, Excel, Images, Audio, Video, Others).
- **REST API**: Simple endpoints for uploading and fetching files from other servers.
- **Large File Support**: Configured to handle up to 500MB uploads (customizable in `Program.cs`).
- **Unique File Naming**: Prevents file name collisions using GUIDs.

## API Endpoints

The server provides separate endpoints for each file type (Images, Audio, Video, Excel, Docs, Pdf, Others).

### 1. Create (Upload)
- **URL**: `POST /api/{category}/upload`
- **Example**: `POST /api/images/upload`
- **Body**: `multipart/form-data` with Key `file`.

### 2. Read (Download / List)
- **Fetch File**: `GET /api/{category}/download/{fileName}`
- **List All**: `GET /api/{category}/list`

### 3. Update (Replace)
- **URL**: `PUT /api/{category}/update/{fileName}`
- **Example**: `PUT /api/images/update/old-guid.png`
- **Body**: `multipart/form-data` with Key `file` (the new file).
- **Note**: This deletes the old file and saves the new one.

### 4. Delete
- **URL**: `DELETE /api/{category}/delete/{fileName}`
- **Example**: `DELETE /api/images/delete/some-guid.png`


## Storage Structure
Files are stored in the `Uploads` directory in separate folders:
```
Uploads/
├── Images/
├── Audio/
├── Video/
├── Excel/
├── Docs/
├── Pdf/
└── Others/
```


## How to Run
1. Open terminal in `FileServer.Api`.
2. Run `dotnet run`.
3. The API will be available at `https://localhost:5001` or `http://localhost:5000` (check terminal output for exact ports).
