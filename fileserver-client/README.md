# FileStore Pro Client

A modern Next.js dashboard to manage files stored on the .NET 9 File Server.

## Features
- **Glassmorphism UI**: Beautiful, premium design with dark mode and smooth animations.
- **Categorized View**: Easily switch between Images, Audio, Video, Docs, etc.
- **Full CRUD**: Support for uploading, downloading, listing, and deleting files.
- **Responsive**: Fully mobile-friendly layout.

## Setup
1. Ensure the .NET API is running at `http://localhost:5273`.
2. Install dependencies:
   ```bash
   npm install
   ```
3. Run the development server:
   ```bash
   npm run dev
   ```
4. Open [http://localhost:3000](http://localhost:3000) in your browser.

## Configuration
The API URL can be changed in `src/services/fileService.js` or by setting the `NEXT_PUBLIC_API_URL` environment variable.
