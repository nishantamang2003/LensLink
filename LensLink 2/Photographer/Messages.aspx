<%@ Page Title="Messages" Language="C#" MasterPageFile="~/Photographer/PhotographerSite.Master" AutoEventWireup="true" CodeBehind="Messages.aspx.cs" Inherits="LensLink_2.Photographer.Messages" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style>
    /* Professional Light Theme Messages Interface CSS */

/* ========================================
   ROOT VARIABLES & THEME SYSTEM
   ======================================== */
:root {
  /* Light Theme Color Palette */
  --primary-50: #f0f4ff;
  --primary-100: #e0e7ff;
  --primary-200: #c7d2fe;
  --primary-300: #a5b4fc;
  --primary-400: #818cf8;
  --primary-500: #667eea;
  --primary-600: #5a6fd8;
  --primary-700: #4c63d2;
  --primary-800: #3730a3;
  --primary-900: #312e81;
  
  --secondary-500: #764ba2;
  --secondary-600: #6a4290;
  
  --neutral-50: #f8f9ff;
  --neutral-100: #f1f3ff;
  --neutral-200: #e0e6ff;
  --neutral-300: #cbd5e1;
  --neutral-400: #94a3b8;
  --neutral-500: #64748b;
  --neutral-600: #475569;
  --neutral-700: #334155;
  --neutral-800: #1e293b;
  --neutral-900: #0f172a;
  
  --success-50: #f0fdf4;
  --success-500: #10b981;
  --success-600: #059669;
  
  --error-50: #fef2f2;
  --error-500: #ef4444;
  --error-600: #dc2626;
  
  --warning-50: #fffbeb;
  --warning-500: #f59e0b;
  --warning-600: #d97706;
  
  /* Semantic Colors */
  --background: #f8f9ff;
  --surface: #ffffff;
  --surface-secondary: var(--neutral-50);
  --border: var(--neutral-200);
  --border-light: rgba(224, 230, 255, 0.6);
  
  --text-primary: #333333;
  --text-secondary: #666666;
  --text-muted: #888888;
  --text-inverse: #ffffff;
  
  /* Component Specific */
  --message-sent-bg: linear-gradient(135deg, var(--primary-500) 0%, var(--secondary-500) 100%);
  --message-received-bg: var(--surface);
  
  /* Layout */
  --container-max-width: 1400px;
  --message-container-height: 650px;
  --sidebar-width: 320px;
  
  /* Spacing Scale */
  --space-1: 0.25rem;   /* 4px */
  --space-2: 0.5rem;    /* 8px */
  --space-3: 0.75rem;   /* 12px */
  --space-4: 1rem;      /* 16px */
  --space-5: 1.25rem;   /* 20px */
  --space-6: 1.5rem;    /* 24px */
  --space-8: 2rem;      /* 32px */
  --space-10: 2.5rem;   /* 40px */
  --space-12: 3rem;     /* 48px */
  --space-16: 4rem;     /* 64px */
  
  /* Typography Scale */
  --text-xs: 0.75rem;
  --text-sm: 0.875rem;
  --text-base: 1rem;
  --text-lg: 1.125rem;
  --text-xl: 1.25rem;
  --text-2xl: 1.5rem;
  
  /* Border Radius */
  --radius-sm: 0.375rem;
  --radius-md: 0.5rem;
  --radius-lg: 0.75rem;
  --radius-xl: 1rem;
  --radius-2xl: 1.5rem;
  --radius-full: 9999px;
  
  /* Shadows */
  --shadow-xs: 0 1px 2px 0 rgb(0 0 0 / 0.05);
  --shadow-sm: 0 1px 3px 0 rgb(0 0 0 / 0.1), 0 1px 2px -1px rgb(0 0 0 / 0.1);
  --shadow-md: 0 4px 6px -1px rgb(0 0 0 / 0.1), 0 2px 4px -2px rgb(0 0 0 / 0.1);
  --shadow-lg: 0 10px 15px -3px rgb(0 0 0 / 0.1), 0 4px 6px -4px rgb(0 0 0 / 0.1);
  --shadow-xl: 0 20px 25px -5px rgb(0 0 0 / 0.1), 0 8px 10px -6px rgb(0 0 0 / 0.1);
  
  /* Transitions */
  --transition-fast: 150ms cubic-bezier(0.4, 0, 0.2, 1);
  --transition-base: 200ms cubic-bezier(0.4, 0, 0.2, 1);
  --transition-slow: 300ms cubic-bezier(0.4, 0, 0.2, 1);
  
  /* Z-Index Scale */
  --z-base: 1;
  --z-raised: 10;
  --z-overlay: 20;
  --z-modal: 30;
  --z-tooltip: 40;
}

/* ========================================
   BASE STYLES & LAYOUT
   ======================================== */

body {
  background: var(--background) !important;
  color: var(--text-primary) !important;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', sans-serif;
  line-height: 1.5;
}

.messages-page {
  min-height: 100vh;
  background: var(--background);
  padding-bottom: var(--space-12);
}

.container-fluid {
  max-width: var(--container-max-width);
  margin: 0 auto;
  padding: var(--space-6);
  background: var(--background);
  color: var(--text-primary);
}

/* ========================================
   MESSAGE CONTAINER
   ======================================== */

.message-container {
  height: var(--message-container-height);
  border: 1px solid var(--border);
  border-radius: var(--radius-xl);
  box-shadow: var(--shadow-lg);
  background: var(--surface);
  overflow: hidden;
  margin-bottom: var(--space-8);
  position: relative;
}

.message-container .row.g-0.h-100 {
  height: 100%;
  overflow: hidden;
}

.message-container .col-md-4,
.message-container .col-md-8 {
  height: 100%;
  overflow: hidden;
}

/* ========================================
   CONVERSATIONS PANEL
   ======================================== */

.conversations-panel {
  height: 100%;
  border-right: 1px solid var(--border);
  background: var(--surface);
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.conversations-panel::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 3px;
  background: var(--message-sent-bg);
  z-index: var(--z-raised);
}

.conversations-header {
  background: var(--message-sent-bg);
  color: var(--text-inverse);
  padding: var(--space-5);
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
  flex-shrink: 0;
}

.conversations-header h6 {
  margin: 0;
  font-weight: 600;
  font-size: var(--text-lg);
  letter-spacing: 0.025em;
}

.conversations-list {
  flex: 1;
  overflow-y: auto;
  padding: var(--space-2) 0;
}

/* Conversation Items */
.conversation-item {
  padding: var(--space-4);
  margin: var(--space-1) var(--space-3);
  border-radius: var(--radius-lg);
  cursor: pointer;
  transition: all var(--transition-base);
  background: var(--surface);
  border: 1px solid var(--border-light);
  position: relative;
  color: var(--text-primary);
}

.conversation-item:hover {
  background: var(--neutral-50);
  border-color: var(--primary-200);
  transform: translateY(-1px);
  box-shadow: var(--shadow-md);
}

.conversation-item.active {
  background: var(--message-sent-bg);
  color: var(--text-inverse);
  border-color: transparent;
  box-shadow: var(--shadow-lg);
  transform: translateY(-1px);
}

.conversation-item.active .conversation-preview,
.conversation-item.active .conversation-time {
  color: rgba(255, 255, 255, 0.8) !important;
}

.conversation-name {
  font-weight: 600;
  font-size: var(--text-base);
  margin-bottom: var(--space-2);
  display: flex;
  justify-content: space-between;
  align-items: center;
  color: inherit;
}

.conversation-preview {
  font-size: var(--text-sm);
  color: var(--text-secondary);
  margin-bottom: var(--space-2);
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  line-height: 1.4;
}

.conversation-time {
  font-size: var(--text-xs);
  color: var(--text-muted);
  font-weight: 500;
}

.unread-badge {
  background: var(--error-500);
  color: var(--text-inverse);
  border-radius: var(--radius-full);
  padding: var(--space-1) var(--space-2);
  font-size: var(--text-xs);
  font-weight: 600;
  min-width: 20px;
  text-align: center;
  line-height: 1;
}

/* ========================================
   CHAT PANEL
   ======================================== */

.chat-panel {
  height: 100%;
  display: flex;
  flex-direction: column;
  background: var(--surface);
}

.chat-header {
  background: var(--surface);
  padding: var(--space-5);
  border-bottom: 1px solid var(--border);
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  box-shadow: var(--shadow-xs);
}

.chat-header h6 {
  margin: 0;
  color: var(--text-primary);
  font-weight: 600;
  font-size: var(--text-xl);
}

.online-status {
  display: flex;
  align-items: center;
  font-size: var(--text-sm);
  color: var(--text-secondary);
  margin-top: var(--space-1);
  font-weight: 500;
}

.status-dot {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  margin-right: var(--space-2);
  background: var(--success-500);
  position: relative;
}

.status-dot::after {
  content: '';
  position: absolute;
  top: -2px;
  left: -2px;
  right: -2px;
  bottom: -2px;
  border-radius: 50%;
  background: var(--success-500);
  opacity: 0.3;
  animation: statusPulse 2s infinite;
}

@keyframes statusPulse {
  0%, 100% { 
    transform: scale(1);
    opacity: 0.3;
  }
  50% { 
    transform: scale(1.3);
    opacity: 0;
  }
}

/* ========================================
   CHAT MESSAGES
   ======================================== */

.chat-messages {
  flex: 1;
  padding: var(--space-5);
  overflow-y: auto;
  background: var(--neutral-50);
  position: relative;
  display: flex;
  flex-direction: column;
  gap: var(--space-3);
  scroll-behavior: smooth;
}

.message-bubble {
  max-width: 70%;
  padding: var(--space-3) var(--space-4);
  border-radius: var(--radius-lg);
  position: relative;
  word-wrap: break-word;
  line-height: 1.5;
  font-size: var(--text-base);
  animation: messageSlideIn 0.25s var(--transition-base);
  box-shadow: var(--shadow-sm);
}

@keyframes messageSlideIn {
  from {
    opacity: 0;
    transform: translateY(16px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.message-sent {
  background: var(--message-sent-bg);
  color: var(--text-inverse);
  align-self: flex-end;
  border-bottom-right-radius: var(--radius-sm);
  box-shadow: var(--shadow-md);
}

.message-received {
  background: var(--message-received-bg);
  color: var(--text-primary);
  align-self: flex-start;
  border: 1px solid var(--border);
  border-bottom-left-radius: var(--radius-sm);
}

.message-time {
  font-size: var(--text-xs);
  margin-top: var(--space-2);
  opacity: 0.7;
  font-weight: 500;
}

.message-sent .message-time {
  color: rgba(255, 255, 255, 0.8);
  text-align: right;
}

.message-received .message-time {
  color: var(--text-muted);
  text-align: left;
}

/* Consecutive messages styling */
.message-bubble.consecutive {
  margin-top: var(--space-2);
}

.message-sent.consecutive {
  border-top-right-radius: var(--radius-sm);
}

.message-received.consecutive {
  border-top-left-radius: var(--radius-sm);
}

/* ========================================
   TYPING INDICATOR
   ======================================== */

.typing-indicator {
  display: none;
  padding: var(--space-3) var(--space-4);
  color: var(--text-secondary);
  font-style: italic;
  font-size: var(--text-sm);
  background: var(--surface);
  border-radius: var(--radius-lg);
  border: 1px solid var(--border);
  max-width: 180px;
  align-self: flex-start;
  box-shadow: var(--shadow-xs);
}

.typing-dots {
  display: inline-block;
  animation: typingBlink 1.4s infinite both;
}

.typing-dots:nth-child(2) { animation-delay: 0.2s; }
.typing-dots:nth-child(3) { animation-delay: 0.4s; }

@keyframes typingBlink {
  0%, 80%, 100% { opacity: 0.3; }
  40% { opacity: 1; }
}

/* ========================================
   CHAT INPUT
   ======================================== */

.chat-input {
  padding: var(--space-4) var(--space-5);
  border-top: 1px solid var(--border);
  background: var(--surface);
  flex-shrink: 0;
  position: sticky;
  bottom: 0;
  z-index: var(--z-overlay);
}

.input-group {
  display: flex;
  align-items: flex-end;
  gap: var(--space-3);
  max-height: 120px;
}

.message-input {
  flex: 1;
  border-radius: var(--radius-full);
  border: 1px solid var(--border);
  padding: var(--space-3) var(--space-4);
  font-size: var(--text-base);
  background: var(--surface);
  transition: all var(--transition-fast);
  resize: vertical;
  min-height: 44px;
  max-height: 100px;
  font-family: inherit;
  outline: none;
  color: var(--text-primary);
  line-height: 1.4;
}

.message-input:focus {
  border-color: var(--primary-500);
  box-shadow: 0 0 0 3px rgb(102 126 234 / 0.1);
  background: var(--surface);
}

.message-input::placeholder {
  color: var(--text-muted);
  font-style: italic;
}

.send-btn {
  background: var(--message-sent-bg);
  border: none;
  border-radius: var(--radius-full);
  padding: var(--space-3) var(--space-5);
  color: var(--text-inverse);
  font-weight: 600;
  font-size: var(--text-sm);
  min-height: 44px;
  transition: all var(--transition-fast);
  cursor: pointer;
  box-shadow: var(--shadow-sm);
  white-space: nowrap;
  letter-spacing: 0.025em;
}

.send-btn:hover:not(:disabled) {
  transform: translateY(-1px);
  box-shadow: var(--shadow-md);
  background: linear-gradient(135deg, var(--primary-600) 0%, var(--secondary-600) 100%);
}

.send-btn:active {
  transform: translateY(0);
}

.send-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
  transform: none;
}

/* ========================================
   SCROLLBAR STYLING
   ======================================== */

.conversations-list::-webkit-scrollbar,
.chat-messages::-webkit-scrollbar {
  width: 6px;
}

.conversations-list::-webkit-scrollbar-track,
.chat-messages::-webkit-scrollbar-track {
  background: var(--neutral-100);
  border-radius: var(--radius-sm);
}

.conversations-list::-webkit-scrollbar-thumb,
.chat-messages::-webkit-scrollbar-thumb {
  background: var(--neutral-300);
  border-radius: var(--radius-sm);
  transition: background var(--transition-fast);
}

.conversations-list::-webkit-scrollbar-thumb:hover,
.chat-messages::-webkit-scrollbar-thumb:hover {
  background: var(--neutral-400);
}

/* Main page scrollbar */
body::-webkit-scrollbar {
  width: 8px;
  background: var(--background);
}

body::-webkit-scrollbar-track {
  background: var(--neutral-200);
  border-radius: var(--radius-sm);
}

body::-webkit-scrollbar-thumb {
  background: var(--neutral-400);
  border-radius: var(--radius-sm);
}

body::-webkit-scrollbar-thumb:hover {
  background: var(--neutral-500);
}

/* ========================================
   UTILITY STATES
   ======================================== */

.empty-state {
  text-align: center;
  color: var(--text-secondary);
  padding: var(--space-16) var(--space-10);
  flex: 1;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
}

.empty-state i {
  font-size: 3rem;
  margin-bottom: var(--space-6);
  color: var(--neutral-300);
}

.empty-state h6 {
  color: var(--text-primary);
  font-weight: 600;
  margin-bottom: var(--space-3);
  font-size: var(--text-lg);
}

.empty-state p {
  line-height: 1.6;
  max-width: 280px;
  color: var(--text-secondary);
}

/* Loading States */
.btn.loading {
  position: relative;
  color: transparent !important;
  cursor: wait;
}

.btn.loading::after {
  content: '';
  position: absolute;
  width: 16px;
  height: 16px;
  top: 50%;
  left: 50%;
  margin: -8px 0 0 -8px;
  border: 2px solid rgba(255, 255, 255, 0.3);
  border-top-color: white;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

/* Message States */
.error-message {
  color: var(--error-600);
  background: var(--error-50);
  border: 1px solid rgb(254 202 202);
  padding: var(--space-3) var(--space-4);
  border-radius: var(--radius-md);
  margin: var(--space-3) 0;
  font-size: var(--text-sm);
  box-shadow: var(--shadow-xs);
}

.success-message {
  color: var(--success-600);
  background: var(--success-50);
  border: 1px solid rgb(187 247 208);
  padding: var(--space-3) var(--space-4);
  border-radius: var(--radius-md);
  margin: var(--space-3) 0;
  font-size: var(--text-sm);
  box-shadow: var(--shadow-xs);
}

/* Scroll Indicators */
.scroll-indicator {
  position: absolute;
  right: var(--space-4);
  background: var(--primary-500);
  color: var(--text-inverse);
  padding: var(--space-2) var(--space-3);
  border-radius: var(--radius-full);
  font-size: var(--text-xs);
  font-weight: 500;
  transition: all var(--transition-fast);
  cursor: pointer;
  z-index: var(--z-overlay);
  box-shadow: var(--shadow-md);
}

.scroll-indicator:hover {
  background: var(--primary-600);
  transform: translateY(-1px);
  box-shadow: var(--shadow-lg);
}

.scroll-to-bottom {
  bottom: 90px;
  display: none;
}

.scroll-to-top {
  top: 80px;
  display: none;
}

/* ========================================
   BUTTON COMPONENTS
   ======================================== */

.btn-outline-secondary {
  border: 1px solid var(--neutral-300);
  color: var(--text-secondary);
  background: var(--surface);
  transition: all var(--transition-fast);
  border-radius: var(--radius-md);
  padding: var(--space-2) var(--space-3);
  font-size: var(--text-sm);
}

.btn-outline-secondary:hover {
  background: var(--neutral-50);
  border-color: var(--primary-500);
  color: var(--primary-600);
  transform: translateY(-1px);
  box-shadow: var(--shadow-sm);
}

.btn-primary:hover {
  background: linear-gradient(135deg, var(--primary-600) 0%, var(--secondary-600) 100%);
}

/* ========================================
   UTILITY CLASSES
   ======================================== */

.clearfix::after {
  content: "";
  display: table;
  clear: both;
}

.sr-only {
  position: absolute;
  width: 1px;
  height: 1px;
  padding: 0;
  margin: -1px;
  overflow: hidden;
  clip: rect(0, 0, 0, 0);
  white-space: nowrap;
  border: 0;
}

/* Force visibility for messenger names */
.show-name {
  display: block !important;
  visibility: visible !important;
  opacity: 1 !important;
}

/* ========================================
   RESPONSIVE DESIGN FIXES
   ======================================== */

@media (max-width: 768px) {
  .container-fluid {
    padding: var(--space-4);
  }
  
  .message-container {
    height: calc(100vh - 2rem);
    border-radius: var(--radius-lg);
    margin-bottom: var(--space-6);
  }
  
  .conversations-panel {
    height: 250px;
    border-right: none;
    border-bottom: 1px solid var(--border);
  }
  
  .chat-panel {
    height: calc(100% - 250px);
  }
  
  .message-bubble {
    max-width: 85%;
    padding: var(--space-3);
    font-size: var(--text-sm);
  }
  
  .conversations-header,
  .chat-header {
    padding: var(--space-4);
  }
  
  .chat-input {
    padding: var(--space-3) var(--space-4);
  }
  
  .conversation-item {
    margin: var(--space-1) var(--space-2);
    padding: var(--space-3);
  }
  
  .send-btn,
  .message-input {
    min-height: 40px;
  }
  
  .send-btn {
    padding: var(--space-2) var(--space-4);
    font-size: var(--text-xs);
  }
  
  .message-input {
    font-size: var(--text-sm);
    max-height: 80px;
  }
}

@media (max-width: 480px) {
  .message-bubble {
    max-width: 90%;
    padding: var(--space-2) var(--space-3);
  }
  
  .conversations-header h6,
  .chat-header h6 {
    font-size: var(--text-base);
  }
  
  .input-group {
    gap: var(--space-2);
  }
  
  .send-btn {
    padding: var(--space-2) var(--space-3);
  }
}

/* ========================================
   ACCESSIBILITY & INTERACTION
   ======================================== */

/* Focus indicators */
.conversation-item:focus,
.message-input:focus,
.send-btn:focus {
  outline: 2px solid var(--primary-500);
  outline-offset: 2px;
}

/* Keyboard navigation */
.conversation-item:focus-visible {
  box-shadow: 0 0 0 3px rgb(102 126 234 / 0.2);
}

/* Reduced motion preferences */
@media (prefers-reduced-motion: reduce) {
  * {
    animation-duration: 0.01ms !important;
    animation-iteration-count: 1 !important;
    transition-duration: 0.01ms !important;
  }
  
  .status-dot::after {
    animation: none;
  }
}

/* High contrast mode support */
@media (prefers-contrast: high) {
  .message-container {
    border: 2px solid var(--neutral-800);
  }
  
  .conversation-item {
    border: 2px solid var(--neutral-400);
  }
  
  .conversation-item.active {
    border: 2px solid var(--primary-700);
  }
  
  .message-bubble {
    border: 1px solid var(--neutral-500);
  }
}

/* ========================================
   CHAT HEADER VISIBILITY FIXES
   ======================================== */

/* Ensure all header content is always visible */
.chat-header * {
  display: block !important;
  visibility: visible !important;
  opacity: 1 !important;
}

.chat-header .user-info {
  display: flex !important;
  flex-direction: column !important;
  align-items: flex-start !important;
}

.chat-header .messenger-name,
.chat-header .contact-name,
.chat-header h6,
.chat-header h5,
.chat-header h4 {
  color: var(--gray-800) !important;
  font-weight: 600 !important;
  font-size: var(--font-size-xl) !important;
  margin: 0 !important;
  display: block !important;
  visibility: visible !important;
  opacity: 1 !important;
  text-overflow: ellipsis;
  overflow: hidden;
  white-space: nowrap;
  max-width: 300px;
}

/* Override any potential hiding styles */
.chat-header [data-contact-name],
.chat-header [data-messenger-name] {
  display: block !important;
  visibility: visible !important;
  opacity: 1 !important;
}

/* ========================================
   CONVERSATION ITEM NAME VISIBILITY
   ======================================== */

.conversation-name {
  font-weight: 600;
  font-size: var(--font-size-base);
  margin-bottom: var(--spacing-sm);
  display: flex !important;
  justify-content: space-between;
  align-items: center;
  visibility: visible !important;
  opacity: 1 !important;
  color: var(--gray-800);
}

.conversation-item.active .conversation-name {
  color: white !important;
  display: flex !important;
  visibility: visible !important;
  opacity: 1 !important;
}

.clearfix::after,
.messages-clearfix::after {
  content: "";
  display: table;
  clear: both;
}

.sr-only {
  position: absolute;
  width: 1px;
  height: 1px;
  padding: 0;
  margin: -1px;
  overflow: hidden;
  clip: rect(0, 0, 0, 0);
  white-space: nowrap;
  border: 0;
}

/* Text utilities for theme consistency */
.text-muted {
  color: var(--text-muted) !important;
}

.text-primary {
  color: var(--text-primary) !important;
}

.text-success {
  color: var(--success-600) !important;
}

/* ========================================
   FORM ENHANCEMENTS
   ======================================== */

.input-group .form-control {
  border-color: var(--border);
}

.input-group .form-control:focus {
  border-color: var(--primary-500);
  box-shadow: 0 0 0 3px rgb(102 126 234 / 0.1);
}

/* Form labels and help text */
small.text-muted {
  color: var(--text-muted) !important;
}

/* ========================================
   PERFORMANCE OPTIMIZATIONS
   ======================================== */

/* Use hardware acceleration for smooth animations */
.message-bubble,
.conversation-item,
.send-btn {
  will-change: transform;
  transform: translateZ(0);
}

/* Optimize repaints and reflows */
.chat-messages {
  contain: layout style paint;
}

.conversations-list {
  contain: layout style paint;
}

/* Optimize scrolling performance */
.chat-messages,
.conversations-list {
  scroll-behavior: smooth;
  -webkit-overflow-scrolling: touch;
}

/* ========================================
   THEME SPECIFIC ENHANCEMENTS
   ======================================== */

/* Page title styling */
.messages-page h2 {
  color: var(--text-primary);
  font-weight: 600;
  margin-bottom: var(--space-6);
}

/* Enhanced light theme contrast */
.conversation-item.active .conversation-name {
  color: var(--text-inverse) !important;
  font-weight: 600;
}

/* Better visual hierarchy */
h1, h2, h3, h4, h5, h6 {
  color: var(--text-primary);
  font-weight: 600;
}

/* Consistent interactive states */
button, .btn {
  transition: all var(--transition-fast);
}

button:hover, .btn:hover {
  transform: translateY(-1px);
}

button:active, .btn:active {
  transform: translateY(0);
}
</style>  
    <!-- Font Awesome for icons -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid messages-page">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2><i class="fas fa-comments me-2"></i>Messages</h2>
            <div class="text-muted">
                <small><i class="fas fa-circle text-success me-1"></i>Online</small>
            </div>
        </div>
        
        <div class="row">
            <div class="col-12">
                <div class="message-container">
                    <div class="row g-0 h-100">
                        <!-- Conversations List -->
                        <div class="col-md-4">
                            <div class="conversations-panel">
                                <div class="conversations-header">
                                    <h6><i class="fas fa-list me-2"></i>Client Messages</h6>
                                </div>
                                
                                <div class="py-2">
                                    <asp:Repeater ID="rptConversations" runat="server">
                                        <ItemTemplate>
                                            <div class="conversation-item" onclick="selectConversation(<%# Eval("ConversationID") %>)" 
                                                 data-conversation-id="<%# Eval("ConversationID") %>">
                                                <div class="conversation-name">
                                                    <span><%# GetOtherParticipantName(Container.DataItem) %></span>
                                                    <%# GetUnreadCount(Container.DataItem) > 0 ? 
                                                        "<span class='unread-badge'>" + GetUnreadCount(Container.DataItem).ToString() + "</span>" : "" %>
                                                </div>
                                                <div class="conversation-preview text-muted">
                                                    <%# GetLastMessage(Container.DataItem) %>
                                                </div>
                                                <div class="conversation-time">
                                                    <%# Eval("LastMessageTime") != DBNull.Value ? 
                                                        Convert.ToDateTime(Eval("LastMessageTime")).ToString("MMM dd, h:mm tt") : 
                                                        Convert.ToDateTime(Eval("UpdatedAt")).ToString("MMM dd, h:mm tt") %>
                                                </div>
                                                <asp:Button ID="btnSelect" runat="server" style="display:none;" 
                                                    CommandName="Select" CommandArgument='<%# Eval("ConversationID") %>' 
                                                    OnCommand="SelectConversation" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                                
                                <asp:Panel ID="pnlNoConversations" runat="server" Visible="false" CssClass="empty-state">
                                    <i class="fas fa-comment-slash"></i>
                                    <h6>No messages yet</h6>
                                    <p class="text-muted mb-0">Client messages will appear here when they contact you</p>
                                </asp:Panel>
                            </div>
                        </div>
                        
                        <!-- Chat Area -->
                        <div class="col-md-8">
                            <asp:Panel ID="pnlChatArea" runat="server" CssClass="chat-panel" Visible="false">
                                <!-- Chat Header -->
                                <div class="chat-header">
                                    <div>
                                        <h6 id="chatParticipantName">Select a conversation</h6>
                                        <div class="online-status">
                                            <span class="status-dot"></span>
                                            <span>Active now</span>
                                        </div>
                                    </div>
                                    <div>
                                        <button type="button" class="btn btn-sm btn-outline-secondary" onclick="refreshMessages()">
                                            <i class="fas fa-sync-alt"></i>
                                        </button>
                                    </div>
                                </div>
                                
                                <!-- Messages with Enhanced Scrolling -->
                                <div class="chat-messages" id="messagesContainer">
                                    <!-- Scroll to Top Button -->
                                    <div class="scroll-indicator scroll-to-top" id="scrollToTop" onclick="scrollToTop()">
                                        <i class="fas fa-chevron-up"></i> Top
                                    </div>
                                    
                                    <asp:Repeater ID="rptMessages" runat="server">
                                        <ItemTemplate>
                                            <div class='message-bubble <%# IsMyMessage(Container.DataItem) ? "message-sent" : "message-received" %>'>
                                                <div class="message-text"><%# Server.HtmlEncode(Eval("MessageContent").ToString()) %></div>
                                                <div class="message-time">
                                                    <%# Convert.ToDateTime(Eval("SentAt")).ToString("MMM dd, h:mm tt") %>
                                                    <%# IsMyMessage(Container.DataItem) ? 
                                                        "<span class='read-status'>" + 
                                                        (Convert.ToBoolean(Eval("IsRead")) ? 
                                                         "<i class='fas fa-check-double text-primary'></i>" : 
                                                         "<i class='fas fa-check'></i>") + 
                                                        "</span>" : "" %>
                                                </div>
                                            </div>
                                            <div class="clearfix"></div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    
                                    <div class="typing-indicator" id="typingIndicator">
                                        <span>Client is typing</span>
                                        <span class="typing-dots">.</span>
                                        <span class="typing-dots">.</span>
                                        <span class="typing-dots">.</span>
                                    </div>
                                    
                                    <!-- Scroll to Bottom Button -->
                                    <div class="scroll-indicator scroll-to-bottom" id="scrollToBottom" onclick="scrollToBottom()">
                                        <i class="fas fa-chevron-down"></i> New
                                    </div>
                                    
                                    <!-- Final clearfix -->
                                    <div class="messages-clearfix"></div>
                                </div>
                                
                                <!-- Input -->
                                <div class="chat-input">
                                    <div class="input-group">
                                        <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control message-input" 
                                                   placeholder="Type your message..." 
                                                   onkeypress="return handleKeyPress(event)"
                                                   oninput="handleTyping()" 
                                                   TextMode="MultiLine" />
                                        <asp:Button ID="btnSend" runat="server" Text="Send" 
                                                  CssClass="btn btn-primary send-btn" OnClick="SendMessage" />
                                    </div>
                                    <small class="text-muted mt-1">Press Enter to send</small>
                                </div>
                            </asp:Panel>
                            
                            <asp:Panel ID="pnlNoChat" runat="server" CssClass="no-messages" Visible="true">
                                <i class="fas fa-comments"></i>
                                <h5>Welcome to Messages</h5>
                                <p class="text-muted">Select a conversation from the left to start messaging with your clients</p>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hdnCurrentConversation" runat="server" />

    <script type="text/javascript">
        let typingTimer;
        const typingDelay = 1000;
        let currentConversationId = null;
        let isUserScrolling = false;
        let scrollTimeout;
        
        function selectConversation(conversationId) {
            try {
                var hiddenField = document.getElementById('<%= hdnCurrentConversation.ClientID %>');
                if (hiddenField) {
                    hiddenField.value = conversationId;
                    currentConversationId = conversationId;
                }
                
                // Remove active class from all items
                var items = document.querySelectorAll('.conversation-item');
                items.forEach(function(item) {
                    item.classList.remove('active');
                });
                
                // Add active class to clicked item
                if (event && event.currentTarget) {
                    event.currentTarget.classList.add('active');
                    
                    var participantNameElement = event.currentTarget.querySelector('.conversation-name span');
                    if (participantNameElement) {
                        var participantName = participantNameElement.textContent;
                        var chatHeader = document.getElementById('chatParticipantName');
                        if (chatHeader) {
                            chatHeader.textContent = participantName;
                        }
                    }
                }
                
                var typingIndicator = document.getElementById('typingIndicator');
                if (typingIndicator) {
                    typingIndicator.style.display = 'none';
                }
                
                __doPostBack('<%= hdnCurrentConversation.UniqueID %>', conversationId);
            } catch (e) {
                console.error('Error selecting conversation:', e);
            }
        }
        
        function handleKeyPress(event) {
            if (event.keyCode === 13 || event.which === 13) {
                if (!event.shiftKey) {
                    event.preventDefault();
                    var sendButton = document.getElementById('<%= btnSend.ClientID %>');
                    if (sendButton && !sendButton.disabled) {
                        sendButton.click();
                    }
                    return false;
                }
            }
            return true;
        }
        
        function handleTyping() {
            clearTimeout(typingTimer);
            
            typingTimer = setTimeout(function() {
                // Hide typing indicator after delay
            }, typingDelay);
        }
        
        function scrollToBottom() {
            try {
                var messages = document.getElementById('messagesContainer');
                if (messages) {
                    isUserScrolling = false;
                    setTimeout(function() {
                        messages.scrollTo({
                            top: messages.scrollHeight,
                            behavior: 'smooth'
                        });
                        highlightScrollbar(messages);
                    }, 50);
                    
                    setTimeout(function() {
                        updateScrollButtons();
                    }, 300);
                }
            } catch (e) {
                console.error('Error scrolling to bottom:', e);
            }
        }
        
        function scrollToTop() {
            try {
                var messages = document.getElementById('messagesContainer');
                if (messages) {
                    isUserScrolling = false;
                    messages.scrollTo({
                        top: 0,
                        behavior: 'smooth'
                    });
                    highlightScrollbar(messages);
                    
                    setTimeout(function() {
                        updateScrollButtons();
                    }, 300);
                }
            } catch (e) {
                console.error('Error scrolling to top:', e);
            }
        }
        
        function updateScrollButtons() {
            try {
                var messages = document.getElementById('messagesContainer');
                var scrollToTopBtn = document.getElementById('scrollToTop');
                var scrollToBottomBtn = document.getElementById('scrollToBottom');
                
                if (messages && scrollToTopBtn && scrollToBottomBtn) {
                    var scrollTop = messages.scrollTop;
                    var scrollHeight = messages.scrollHeight;
                    var clientHeight = messages.clientHeight;
                    var scrollPercentage = (scrollTop / (scrollHeight - clientHeight)) * 100;
                    
                    if (scrollTop > 300) {
                        scrollToTopBtn.style.display = 'block';
                    } else {
                        scrollToTopBtn.style.display = 'none';
                    }
                    
                    if (scrollPercentage < 95 && scrollHeight > clientHeight + 100) {
                        scrollToBottomBtn.style.display = 'block';
                    } else {
                        scrollToBottomBtn.style.display = 'none';
                    }
                }
            } catch (e) {
                console.error('Error updating scroll buttons:', e);
            }
        }
        
        function setupScrollListener() {
            try {
                var messages = document.getElementById('messagesContainer');
                if (messages) {
                    messages.addEventListener('scroll', function() {
                        isUserScrolling = true;
                        clearTimeout(scrollTimeout);
                        
                        scrollTimeout = setTimeout(function() {
                            updateScrollButtons();
                            isUserScrolling = false;
                        }, 150);
                        
                        updateScrollButtons();
                    });
                }
            } catch (e) {
                console.error('Error setting up scroll listener:', e);
            }
        }
        
        function refreshMessages() {
            try {
                if (currentConversationId) {
                    var refreshBtn = document.querySelector('.fa-sync-alt');
                    if (refreshBtn) {
                        refreshBtn.classList.add('fa-spin');
                        setTimeout(function() {
                            refreshBtn.classList.remove('fa-spin');
                        }, 1000);
                    }
                    
                    var messages = document.getElementById('messagesContainer');
                    var wasAtBottom = false;
                    if (messages) {
                        var scrollTop = messages.scrollTop;
                        var scrollHeight = messages.scrollHeight;
                        var clientHeight = messages.clientHeight;
                        wasAtBottom = (scrollTop + clientHeight >= scrollHeight - 50);
                    }
                    
                    __doPostBack('<%= hdnCurrentConversation.UniqueID %>', currentConversationId);
                    
                    setTimeout(function() {
                        if (wasAtBottom && !isUserScrolling) {
                            scrollToBottom();
                        }
                        updateScrollButtons();
                        initializeMessageDisplay();
                    }, 100);
                }
            } catch (e) {
                console.error('Error refreshing messages:', e);
            }
        }
        
        function highlightScrollbar(element) {
            if (!element) return;
            
            try {
                element.classList.add('scrollbar-highlight');
                setTimeout(() => {
                    element.classList.remove('scrollbar-highlight');
                }, 2000);
            } catch (e) {
                console.error('Error highlighting scrollbar:', e);
            }
        }
        
        function initializeMessageDisplay() {
            try {
                var messagesContainer = document.getElementById('messagesContainer');
                if (!messagesContainer) return;
                
                var messageBubbles = messagesContainer.querySelectorAll('.message-bubble');
                messageBubbles.forEach(function(bubble, index) {
                    bubble.style.display = 'block';
                    bubble.style.visibility = 'visible';
                    
                    if (!bubble.querySelector('.message-clearfix')) {
                        var clearfix = document.createElement('div');
                        clearfix.className = 'message-clearfix';
                        clearfix.style.clear = 'both';
                        clearfix.style.height = '0';
                        clearfix.style.lineHeight = '0';
                        bubble.appendChild(clearfix);
                    }
                });
                
                if (!messagesContainer.querySelector('.messages-clearfix')) {
                    var containerClearfix = document.createElement('div');
                    containerClearfix.className = 'messages-clearfix';
                    containerClearfix.style.clear = 'both';
                    containerClearfix.style.height = '0';
                    messagesContainer.appendChild(containerClearfix);
                }
                
                messagesContainer.style.display = 'none';
                messagesContainer.offsetHeight;
                messagesContainer.style.display = 'block';
                
            } catch (e) {
                console.error('Error initializing message display:', e);
            }
        }
        
        function fixMessageLayout() {
            try {
                var messagesContainer = document.getElementById('messagesContainer');
                if (!messagesContainer) return;
                
                var messages = messagesContainer.querySelectorAll('.message-bubble');
                messages.forEach(function(message, index) {
                    message.style.position = 'relative';
                    message.style.marginBottom = '20px';
                    
                    if (message.scrollWidth > message.clientWidth || 
                        message.textContent.length > 100) {
                        message.classList.add('long-message');
                    }
                    
                    var messageText = message.querySelector('.message-text') || message;
                    if (messageText) {
                        messageText.style.wordWrap = 'break-word';
                        messageText.style.overflowWrap = 'break-word';
                        messageText.style.whiteSpace = 'pre-wrap';
                    }
                });
                
                setTimeout(function() {
                    updateScrollButtons();
                }, 100);
                
            } catch (e) {
                console.error('Error fixing message layout:', e);
            }
        }
        
        function initializeMessaging() {
            try {
                setupScrollListener();
                initializeMessageDisplay();
                fixMessageLayout();
                
                setTimeout(function() {
                    if (!isUserScrolling) {
                        scrollToBottom();
                    }
                    updateScrollButtons();
                }, 300);
                
                focusMessageInput();
                
            } catch (e) {
                console.error('Error initializing messaging:', e);
            }
        }
        
        function focusMessageInput() {
            try {
                var messageInput = document.getElementById('<%= txtMessage.ClientID %>');
                if (messageInput && messageInput.offsetParent !== null) {
                    setTimeout(function() {
                        messageInput.focus();
                    }, 200);
                }
            } catch (e) {
                console.error('Error focusing message input:', e);
            }
        }
        
        function handleNewMessage() {
            try {
                var messages = document.getElementById('messagesContainer');
                if (messages && !isUserScrolling) {
                    var scrollTop = messages.scrollTop;
                    var scrollHeight = messages.scrollHeight;
                    var clientHeight = messages.clientHeight;
                    var isNearBottom = (scrollTop + clientHeight >= scrollHeight - 100);

                    initializeMessageDisplay();
                    fixMessageLayout();

                    if (isNearBottom) {
                        setTimeout(function() {
                            scrollToBottom();
                        }, 150);
                    }
                }
                updateScrollButtons();
            } catch (e) {
                console.error('Error handling new message:', e);
            }
        }
        
        window.onload = function() {
            try {
                initializeMessaging();
                
                var hiddenField = document.getElementById('<%= hdnCurrentConversation.ClientID %>');
                if (hiddenField && hiddenField.value) {
                    currentConversationId = hiddenField.value;
                    
                    var activeItem = document.querySelector('[data-conversation-id="' + currentConversationId + '"]');
                    if (activeItem) {
                        activeItem.classList.add('active');
                        var participantNameElement = activeItem.querySelector('.conversation-name span');
                        if (participantNameElement) {
                            var participantName = participantNameElement.textContent;
                            var chatHeader = document.getElementById('chatParticipantName');
                            if (chatHeader) {
                                chatHeader.textContent = participantName;
                            }
                        }
                    }
                }
            } catch (e) {
                console.error('Error in window.onload:', e);
            }
        };
        
        document.addEventListener('DOMContentLoaded', function() {
            try {
                var messageInput = document.getElementById('<%= txtMessage.ClientID %>');
                if (messageInput) {
                    messageInput.addEventListener('keydown', function(e) {
                        if (e.key === 'Enter' && !e.shiftKey) {
                            e.preventDefault();
                            var sendButton = document.getElementById('<%= btnSend.ClientID %>');
                            if (sendButton && !sendButton.disabled) {
                                sendButton.click();
                            }
                        }
                    });
                }

                setupScrollListener();

                setTimeout(function () {
                    initializeMessageDisplay();
                    fixMessageLayout();
                }, 100);

            } catch (e) {
                console.error('Error in DOMContentLoaded:', e);
            }
        });

        document.addEventListener('visibilitychange', function () {
            try {
                if (document.visibilityState === 'visible' && currentConversationId) {
                    setTimeout(function () {
                        refreshMessages();
                    }, 200);
                }
            } catch (e) {
                console.error('Error in visibility change handler:', e);
            }
        });

        setInterval(function () {
            try {
                if (currentConversationId && document.visibilityState === 'visible') {
                    refreshMessages();
                }
            } catch (e) {
                console.error('Error in auto-refresh:', e);
            }
        }, 30000);

        let isProcessing = false;

        function preventDoubleSubmit() {
            if (isProcessing) {
                return false;
            }
            isProcessing = true;
            setTimeout(function () {
                isProcessing = false;
            }, 2000);
            return true;
        }

        setTimeout(function () {
            handleNewMessage();
        }, 200);
    </script>
</asp:Content>