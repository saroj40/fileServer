'use client';

import React, { useState, useEffect, useCallback } from 'react';
import { fileService } from '@/services/fileService';
import {
  Upload, HardDrive, FileText, Image as ImageIcon,
  Music, Video, FileSpreadsheet, File as FileIcon,
  Trash2, Download, RefreshCw, Plus, CheckCircle2, AlertCircle, Eye
} from 'lucide-react';

import { motion, AnimatePresence } from 'framer-motion';

const CATEGORY_ICONS = {
  Images: <ImageIcon className="w-5 h-5" />,
  Audio: <Music className="w-5 h-5" />,
  Video: <Video className="w-5 h-5" />,
  Excel: <FileSpreadsheet className="w-5 h-5" />,
  Docs: <FileText className="w-5 h-5" />,
  Pdf: <FileText className="w-5 h-5 text-red-400" />,
  Others: <FileIcon className="w-5 h-5" />
};

export default function Home() {
  const [selectedCategory, setSelectedCategory] = useState('Images');
  const [files, setFiles] = useState([]);
  const [loading, setLoading] = useState(false);
  const [uploading, setUploading] = useState(false);
  const [status, setStatus] = useState(null); // { type: 'success' | 'error', message: '' }

  const fetchFiles = useCallback(async () => {
    setLoading(true);
    try {
      const data = await fileService.listFiles(selectedCategory);
      setFiles(data);
    } catch (error) {
      console.error('Failed to fetch files:', error);
      showStatus('error', 'Could not connect to the File Server API.');
    } finally {
      setLoading(false);
    }
  }, [selectedCategory]);

  useEffect(() => {
    fetchFiles();
  }, [fetchFiles]);

  const showStatus = (type, message) => {
    setStatus({ type, message });
    setTimeout(() => setStatus(null), 5000);
  };

  const handleFileUpload = async (e) => {
    const file = e.target.files[0];
    if (!file) return;

    setUploading(true);
    try {
      await fileService.uploadFile(selectedCategory, file);
      showStatus('success', 'File uploaded successfully!');
      fetchFiles();
    } catch (error) {
      const serverMessage = error.response?.data || error.message;
      showStatus('error', typeof serverMessage === 'string' ? serverMessage : 'Upload failed. Check file type.');
    } finally {
      setUploading(false);
      e.target.value = ''; // Reset input
    }

  };

  const handleDelete = async (fileName) => {
    if (!confirm('Are you sure you want to delete this file?')) return;

    try {
      await fileService.deleteFile(selectedCategory, fileName);
      showStatus('success', 'File deleted successfully.');
      fetchFiles();
    } catch (error) {
      showStatus('error', 'Delete failed.');
    }
  };

  const getAcceptAttribute = () => {
    switch (selectedCategory) {
      case 'Images': return 'image/*';
      case 'Audio': return 'audio/*';
      case 'Video': return 'video/*';
      case 'Excel': return '.xlsx,.xls,.csv';
      case 'Docs': return '.docx,.doc,.txt,.odt';
      case 'Pdf': return '.pdf';
      default: return '*';
    }
  };

  return (
    <main className="min-h-screen p-4 md:p-12 font-[family-name:var(--font-geist-sans)]">
      {/* Header */}
      <header className="max-w-6xl mx-auto mb-12 flex flex-col md:flex-row justify-between items-center gap-6">
        <div>
          <h1 className="text-4xl font-bold gradient-text mb-2 flex items-center gap-3">
            <HardDrive className="w-10 h-10 text-primary" />
            FileStore Pro
          </h1>
          <p className="text-slate-400">Manage your documents across servers with ease.</p>
        </div>

        <div className="flex gap-4">
          <label className="flex items-center gap-2 px-6 py-3 bg-primary hover:bg-indigo-600 transition-colors text-white rounded-xl font-medium cursor-pointer shadow-lg shadow-primary/20">
            {uploading ? (
              <RefreshCw className="w-5 h-5 animate-spin" />
            ) : (
              <Plus className="w-5 h-5" />
            )}
            {uploading ? 'Uploading...' : 'Upload New'}
            <input
              type="file"
              className="hidden"
              onChange={handleFileUpload}
              disabled={uploading}
              accept={getAcceptAttribute()}
            />
          </label>
        </div>
      </header>


      {/* Notification */}
      <AnimatePresence>
        {status && (
          <motion.div
            initial={{ opacity: 0, y: -20 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -20 }}
            className={`fixed top-6 right-4 z-50 px-6 py-3 rounded-xl glass-card flex items-center gap-3 border ${status.type === 'success' ? 'border-green-500/50 text-green-400' : 'border-red-500/50 text-red-400'}`}
          >
            {status.type === 'success' ? <CheckCircle2 className="w-5 h-5" /> : <AlertCircle className="w-5 h-5" />}
            {status.message}
          </motion.div>
        )}
      </AnimatePresence>

      <div className="max-w-6xl mx-auto grid grid-cols-1 md:grid-cols-4 gap-8">
        {/* Sidebar Navigation */}
        <aside className="md:col-span-1 space-y-2">
          <h2 className="text-sm font-semibold text-slate-500 uppercase tracking-wider mb-4 px-4">Categories</h2>
          {fileService.CATEGORIES.map((cat) => (
            <button
              key={cat}
              onClick={() => setSelectedCategory(cat)}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-xl transition-all duration-200 ${selectedCategory === cat
                ? 'bg-primary/20 text-primary border border-primary/30'
                : 'text-slate-400 hover:bg-slate-800/40 hover:text-slate-200'
                }`}
            >
              {CATEGORY_ICONS[cat]}
              <span className="font-medium">{cat}</span>
            </button>
          ))}
        </aside>

        {/* File Content Area */}
        <div className="md:col-span-3 space-y-6">
          <div className="glass-card rounded-2xl p-6 min-h-[500px]">
            <div className="flex justify-between items-center mb-6">
              <h3 className="text-xl font-semibold flex items-center gap-2">
                {CATEGORY_ICONS[selectedCategory]}
                {selectedCategory}
              </h3>
              <span className="text-sm text-slate-500">{files.length} files found</span>
            </div>

            {loading ? (
              <div className="flex flex-col items-center justify-center py-20 gap-4">
                <RefreshCw className="w-10 h-10 animate-spin text-primary/50" />
                <p className="text-slate-500">Fetching your files...</p>
              </div>
            ) : files.length === 0 ? (
              <div className="flex flex-col items-center justify-center py-20 gap-4 opacity-50">
                <Upload className="w-16 h-16 text-slate-600" />
                <p className="text-slate-500">No files in this category yet.</p>
              </div>
            ) : (
              <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
                {files.map((file) => (
                  <motion.div
                    layout
                    key={file}
                    initial={{ opacity: 0, scale: 0.9 }}
                    animate={{ opacity: 1, scale: 1 }}
                    className="p-4 rounded-xl bg-slate-800/30 border border-slate-700/50 hover:border-primary/40 transition-all group"
                  >
                    <div className="flex items-start justify-between mb-4">
                      <div className="p-2 bg-slate-700/50 rounded-lg group-hover:bg-primary/20 transition-colors">
                        {CATEGORY_ICONS[selectedCategory]}
                      </div>
                      <div className="flex gap-2">
                        <a
                          href={fileService.getPreviewUrl(selectedCategory, file)}
                          target="_blank"
                          rel="noreferrer"
                          className="p-1.5 text-slate-400 hover:text-primary transition-colors"
                          title="Preview"
                        >
                          <Eye className="w-4 h-4" />
                        </a>
                        <a
                          href={fileService.getDownloadUrl(selectedCategory, file)}
                          target="_blank"
                          rel="noreferrer"
                          className="p-1.5 text-slate-400 hover:text-emerald-400 transition-colors"
                          title="Download"
                        >
                          <Download className="w-4 h-4" />
                        </a>

                        <button
                          onClick={() => handleDelete(file)}
                          className="p-1.5 text-slate-400 hover:text-red-400 transition-colors"
                          title="Delete"
                        >
                          <Trash2 className="w-4 h-4" />
                        </button>
                      </div>
                    </div>
                    <p className="text-sm font-medium truncate text-slate-200" title={file}>
                      {file}
                    </p>
                    <p className="text-xs text-slate-500 mt-1 capitalize">
                      {selectedCategory.slice(0, -1)} file
                    </p>
                  </motion.div>
                ))}
              </div>
            )}
          </div>

          {/* Quick Info */}
          <div className="glass-card rounded-2xl p-6 flex items-center justify-between text-slate-400">
            <div className="flex items-center gap-4">
              <div className="p-3 bg-indigo-500/10 rounded-full">
                <AlertCircle className="w-6 h-6 text-indigo-400" />
              </div>
              <div>
                <p className="text-sm font-medium text-slate-300">Fast Sync Enabled</p>
                <p className="text-xs">All files are versioned and stored securely across locations.</p>
              </div>
            </div>
            <button className="text-xs hover:text-white underline underline-offset-4" onClick={fetchFiles}>
              Refresh List
            </button>
          </div>
        </div>
      </div>
    </main>
  );
}
