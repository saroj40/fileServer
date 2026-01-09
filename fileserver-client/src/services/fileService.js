import axios from 'axios';

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5273/api';

const apiClient = axios.create({
    baseURL: API_BASE_URL,
});

export const fileService = {
    // Upload a file to a specific category
    uploadFile: async (category, file) => {
        const formData = new FormData();
        formData.append('file', file);
        const response = await apiClient.post(`/${category.toLowerCase()}/upload`, formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
        return response.data;
    },

    // List files in a category
    listFiles: async (category) => {
        const response = await apiClient.get(`/${category.toLowerCase()}/list`);
        return response.data;
    },

    // Delete a file from a category
    deleteFile: async (category, fileName) => {
        const response = await apiClient.delete(`/${category.toLowerCase()}/delete/${fileName}`);
        return response.data;
    },

    // Update/Replace a file
    updateFile: async (category, fileName, newFile) => {
        const formData = new FormData();
        formData.append('file', newFile);
        const response = await apiClient.put(`/${category.toLowerCase()}/update/${fileName}`, formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
        return response.data;
    },

    // Get preview URL (Inline viewing)
    getPreviewUrl: (category, fileName) => {
        return `${API_BASE_URL}/${category.toLowerCase()}/download/${fileName}?preview=true`;
    },

    // Get download URL (Direct download)
    getDownloadUrl: (category, fileName) => {
        return `${API_BASE_URL}/${category.toLowerCase()}/download/${fileName}`;
    },

    // Categories supported by the server
    CATEGORIES: ['Images', 'Audio', 'Video', 'Excel', 'Docs', 'Pdf', 'Others'],
};
