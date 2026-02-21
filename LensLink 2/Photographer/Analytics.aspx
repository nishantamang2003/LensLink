<%@ Page Title="Analytics Dashboard" Language="C#" MasterPageFile="~/Photographer/PhotographerSite.Master" AutoEventWireup="true" CodeBehind="Analytics.aspx.cs" Inherits="LensLink_2.Photographer.Analytics" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/3.9.1/chart.min.js"></script>
    <style>
        .analytics-container {
            max-width: 1400px;
            margin: 20px auto;
            padding: 20px;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .analytics-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 30px;
            border-radius: 15px;
            margin-bottom: 30px;
            text-align: center;
            box-shadow: 0 8px 25px rgba(0,0,0,0.1);
        }

        .stats-overview {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }

        .stat-card {
            background: white;
            border-radius: 15px;
            padding: 25px;
            text-align: center;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
            border-left: 5px solid;
            transition: transform 0.3s ease;
        }

        .stat-card:hover {
            transform: translateY(-5px);
        }

        .stat-card.revenue { border-left-color: #4CAF50; }
        .stat-card.bookings { border-left-color: #2196F3; }
        .stat-card.clients { border-left-color: #FF9800; }
        .stat-card.rating { border-left-color: #9C27B0; }

        .stat-value {
            font-size: 2.5rem;
            font-weight: 700;
            margin: 10px 0;
            color: #333;
        }

        .stat-label {
            font-size: 1rem;
            color: #666;
            text-transform: uppercase;
            letter-spacing: 1px;
        }

        .chart-section {
            background: white;
            border-radius: 15px;
            padding: 30px;
            margin-bottom: 30px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }

        .chart-title {
            font-size: 1.5rem;
            font-weight: 600;
            margin-bottom: 20px;
            color: #333;
            border-bottom: 2px solid #f0f0f0;
            padding-bottom: 10px;
        }

        .chart-container {
            position: relative;
            height: 400px;
            margin-bottom: 20px;
        }

        .chart-container.small {
            height: 300px;
        }

        .chart-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 30px;
        }

        .filter-section {
            background: white;
            border-radius: 15px;
            padding: 20px;
            margin-bottom: 30px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }

        .filter-row {
            display: flex;
            gap: 20px;
            align-items: end;
            flex-wrap: wrap;
        }

        .filter-group {
            display: flex;
            flex-direction: column;
            min-width: 150px;
        }

        .filter-group label {
            font-weight: 600;
            margin-bottom: 5px;
            color: #333;
        }

        .form-control {
            padding: 8px 12px;
            border: 2px solid #e1e5e9;
            border-radius: 8px;
            font-size: 14px;
        }

        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border: none;
            padding: 10px 25px;
            border-radius: 8px;
            color: white;
            font-weight: 600;
            cursor: pointer;
            transition: transform 0.3s;
        }

        .btn-primary:hover {
            transform: translateY(-2px);
        }

        @media (max-width: 768px) {
            .chart-grid {
                grid-template-columns: 1fr;
            }
            .filter-row {
                flex-direction: column;
                align-items: stretch;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="analytics-container">
        <!-- Header -->
        <div class="analytics-header">
            <h1>📊 Analytics Dashboard</h1>
            <p>Comprehensive insights into your photography business performance</p>
        </div>

        <!-- Filter Section -->
        <div class="filter-section">
            <div class="filter-row">
                <div class="filter-group">
                    <label for="ddlTimeRange">Time Period</label>
                    <asp:DropDownList ID="ddlTimeRange" runat="server" CssClass="form-control">
                        <asp:ListItem Value="30" Text="Last 30 Days" />
                        <asp:ListItem Value="90" Text="Last 3 Months" />
                        <asp:ListItem Value="180" Text="Last 6 Months" />
                        <asp:ListItem Value="365" Text="Last Year" Selected="True" />
                        <asp:ListItem Value="0" Text="All Time" />
                    </asp:DropDownList>
                </div>
                <div class="filter-group">
                    <label for="txtStartDate">Start Date</label>
                    <asp:TextBox ID="txtStartDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="filter-group">
                    <label for="txtEndDate">End Date</label>
                    <asp:TextBox ID="txtEndDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="filter-group">
                    <label>&nbsp;</label>
                    <asp:Button ID="btnApplyFilters" runat="server" Text="Apply Filters" CssClass="btn-primary" OnClick="btnApplyFilters_Click" />
                </div>
            </div>
        </div>

        <!-- Stats Overview -->
        <div class="stats-overview">
            <div class="stat-card revenue">
                <div class="stat-label">Total Revenue</div>
                <div class="stat-value"><asp:Literal ID="litTotalRevenue" runat="server" Text="$0.00"></asp:Literal></div>
            </div>
            <div class="stat-card bookings">
                <div class="stat-label">Total Bookings</div>
                <div class="stat-value"><asp:Literal ID="litTotalBookings" runat="server" Text="0"></asp:Literal></div>
            </div>
            <div class="stat-card clients">
                <div class="stat-label">Unique Clients</div>
                <div class="stat-value"><asp:Literal ID="litUniqueClients" runat="server" Text="0"></asp:Literal></div>
            </div>
            <div class="stat-card rating">
                <div class="stat-label">Avg. Rating</div>
                <div class="stat-value"><asp:Literal ID="litAverageRating" runat="server" Text="0.0"></asp:Literal></div>
            </div>
        </div>

        <!-- Revenue Chart -->
        <div class="chart-section">
            <h3 class="chart-title">💰 Revenue Over Time</h3>
            <div class="chart-container">
                <canvas id="revenueChart"></canvas>
            </div>
        </div>

        <!-- Two Column Charts -->
        <div class="chart-grid">
            <!-- Booking Status Pie Chart -->
            <div class="chart-section">
                <h3 class="chart-title">📋 Booking Status Distribution</h3>
                <div class="chart-container small">
                    <canvas id="statusChart"></canvas>
                </div>
            </div>

            <!-- Event Types Pie Chart -->
            <div class="chart-section">
                <h3 class="chart-title">📸 Event Types</h3>
                <div class="chart-container small">
                    <canvas id="eventTypeChart"></canvas>
                </div>
            </div>
        </div>

        <!-- Monthly Bookings Chart -->
        <div class="chart-section">
            <h3 class="chart-title">📅 Monthly Bookings Trend</h3>
            <div class="chart-container">
                <canvas id="monthlyBookingsChart"></canvas>
            </div>
        </div>

        <!-- Two Column Charts -->
        <div class="chart-grid">
            <!-- Payment Status Chart -->
            <div class="chart-section">
                <h3 class="chart-title">💳 Payment Status</h3>
                <div class="chart-container small">
                    <canvas id="paymentStatusChart"></canvas>
                </div>
            </div>

            <!-- Average Booking Value Chart -->
            <div class="chart-section">
                <h3 class="chart-title">💵 Avg. Booking Value by Event Type</h3>
                <div class="chart-container small">
                    <canvas id="avgValueChart"></canvas>
                </div>
            </div>
        </div>
    </div>

    <!-- Hidden fields for chart data -->
    <asp:HiddenField ID="hdnRevenueData" runat="server" />
    <asp:HiddenField ID="hdnStatusData" runat="server" />
    <asp:HiddenField ID="hdnEventTypeData" runat="server" />
    <asp:HiddenField ID="hdnMonthlyData" runat="server" />
    <asp:HiddenField ID="hdnPaymentStatusData" runat="server" />
    <asp:HiddenField ID="hdnAvgValueData" runat="server" />

    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function() {
            initializeCharts();
        });

        function initializeCharts() {
            // Revenue Over Time Chart
            const revenueData = JSON.parse(document.getElementById('<%= hdnRevenueData.ClientID %>').value || '[]');
            createRevenueChart(revenueData);

            // Booking Status Pie Chart
            const statusData = JSON.parse(document.getElementById('<%= hdnStatusData.ClientID %>').value || '[]');
            createStatusChart(statusData);

            // Event Types Pie Chart
            const eventTypeData = JSON.parse(document.getElementById('<%= hdnEventTypeData.ClientID %>').value || '[]');
            createEventTypeChart(eventTypeData);

            // Monthly Bookings Chart
            const monthlyData = JSON.parse(document.getElementById('<%= hdnMonthlyData.ClientID %>').value || '[]');
            createMonthlyBookingsChart(monthlyData);

            // Payment Status Chart
            const paymentStatusData = JSON.parse(document.getElementById('<%= hdnPaymentStatusData.ClientID %>').value || '[]');
            createPaymentStatusChart(paymentStatusData);

            // Average Value Chart
            const avgValueData = JSON.parse(document.getElementById('<%= hdnAvgValueData.ClientID %>').value || '[]');
            createAvgValueChart(avgValueData);
        }

        function createRevenueChart(data) {
            const ctx = document.getElementById('revenueChart').getContext('2d');
            new Chart(ctx, {
                type: 'line',
                data: {
                    labels: data.map(item => item.date),
                    datasets: [{
                        label: 'Revenue ($)',
                        data: data.map(item => item.revenue),
                        borderColor: '#4CAF50',
                        backgroundColor: 'rgba(76, 175, 80, 0.1)',
                        borderWidth: 3,
                        fill: true,
                        tension: 0.4
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: true,
                            position: 'top'
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                callback: function(value) {
                                    return '$' + value.toLocaleString();
                                }
                            }
                        }
                    }
                }
            });
        }

        function createStatusChart(data) {
            const ctx = document.getElementById('statusChart').getContext('2d');
            new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: data.map(item => item.status),
                    datasets: [{
                        data: data.map(item => item.count),
                        backgroundColor: [
                            '#4CAF50', // Completed
                            '#2196F3', // Confirmed  
                            '#FF9800', // Pending
                            '#F44336', // Cancelled
                            '#9C27B0'  // Other
                        ],
                        borderWidth: 3,
                        borderColor: '#fff'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom',
                            labels: {
                                padding: 20,
                                font: {
                                    size: 12
                                }
                            }
                        }
                    }
                }
            });
        }

        function createEventTypeChart(data) {
            const ctx = document.getElementById('eventTypeChart').getContext('2d');
            new Chart(ctx, {
                type: 'pie',
                data: {
                    labels: data.map(item => item.eventType),
                    datasets: [{
                        data: data.map(item => item.count),
                        backgroundColor: [
                            '#FF6B6B', '#4ECDC4', '#45B7D1', '#96CEB4', '#FFEAA7',
                            '#DDA0DD', '#98D8C8', '#F7DC6F', '#BB8FCE', '#85C1E9'
                        ],
                        borderWidth: 3,
                        borderColor: '#fff'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom',
                            labels: {
                                padding: 20,
                                font: {
                                    size: 12
                                }
                            }
                        }
                    }
                }
            });
        }

        function createMonthlyBookingsChart(data) {
            const ctx = document.getElementById('monthlyBookingsChart').getContext('2d');
            new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: data.map(item => item.month),
                    datasets: [{
                        label: 'Bookings',
                        data: data.map(item => item.bookings),
                        backgroundColor: 'rgba(33, 150, 243, 0.8)',
                        borderColor: '#2196F3',
                        borderWidth: 2,
                        borderRadius: 8,
                        borderSkipped: false,
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: true,
                            position: 'top'
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                stepSize: 1
                            }
                        }
                    }
                }
            });
        }

        function createPaymentStatusChart(data) {
            const ctx = document.getElementById('paymentStatusChart').getContext('2d');
            new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: data.map(item => item.status),
                    datasets: [{
                        data: data.map(item => item.count),
                        backgroundColor: [
                            '#4CAF50', // Completed
                            '#FF9800', // Pending
                            '#F44336', // Failed
                            '#9E9E9E'  // Refunded
                        ],
                        borderWidth: 3,
                        borderColor: '#fff'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom',
                            labels: {
                                padding: 20,
                                font: {
                                    size: 12
                                }
                            }
                        }
                    }
                }
            });
        }

        function createAvgValueChart(data) {
            const ctx = document.getElementById('avgValueChart').getContext('2d');
            new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: data.map(item => item.eventType),
                    datasets: [{
                        label: 'Average Value ($)',
                        data: data.map(item => item.avgValue),
                        backgroundColor: 'rgba(156, 39, 176, 0.8)',
                        borderColor: '#9C27B0',
                        borderWidth: 2,
                        borderRadius: 8,
                        borderSkipped: false,
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: true,
                            position: 'top'
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                callback: function(value) {
                                    return '$' + value.toLocaleString();
                                }
                            }
                        }
                    },
                    indexAxis: 'y'
                }
            });
        }
    </script>
</asp:Content>