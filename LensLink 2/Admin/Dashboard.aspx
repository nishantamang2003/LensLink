<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Admin/AdminSite.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="LensLink_2.Admin.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .dashboard-cards {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
            gap: 20px;
            margin-top: 20px;
        }

        .card {
            background: #fff;
            border-radius: 12px;
            padding: 20px;
            text-align: center;
            box-shadow: 0px 4px 10px rgba(0,0,0,0.1);
            transition: transform 0.2s ease;
            cursor: pointer;
        }

        .card:hover {
            transform: translateY(-5px);
            background: #f9f9f9;
        }

        .card h3 {
            font-size: 18px;
            margin-bottom: 10px;
            color: #555;
        }

        .card span {
            font-size: 26px;
            font-weight: bold;
            color: #2c3e50;
        }

        .shortcut-cards {
            margin-top: 40px;
        }

        .shortcut-cards h2 {
            margin-bottom: 15px;
            font-size: 20px;
            color: #333;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <div class="dashboard-header">
            <h2>Welcome, <asp:Label ID="lblAdminName" runat="server" Text=""></asp:Label></h2>
            <p class="text-muted">Here’s a quick overview of your system</p>
        </div>

        <!-- Stats Cards -->
        <div class="dashboard-cards">
            <div class="card">
                <h3>Total Users</h3>
                <span><asp:Label ID="lblTotalUsers" runat="server" Text="0"></asp:Label></span>
            </div>

            <div class="card">
                <h3>Active Users</h3>
                <span><asp:Label ID="lblActiveUsers" runat="server" Text="0"></asp:Label></span>
            </div>

            <div class="card">
                <h3>Total Bookings</h3>
                <span><asp:Label ID="lblTotalBookings" runat="server" Text="0"></asp:Label></span>
            </div>

            <div class="card">
                <h3>Pending Bookings</h3>
                <span><asp:Label ID="lblPendingBookings" runat="server" Text="0"></asp:Label></span>
            </div>
        </div>

        <!-- Shortcut Navigation -->
        <div class="shortcut-cards">
            <h2>Quick Shortcuts</h2>
            <div class="dashboard-cards">
                <a href="Photographers.aspx" class="card">
                    <h3>Manage Photographers</h3>
                </a>
                <a href="Bookings.aspx" class="card">
                    <h3>View Bookings</h3>
                </a>
                <a href="Clients.aspx" class="card">
                    <h3>Manage Clients</h3>
                </a>
                <a href="Settings.aspx" class="card">
                    <h3>System Settings</h3>
                </a>
            </div>
        </div>
    </div>
</asp:Content>
