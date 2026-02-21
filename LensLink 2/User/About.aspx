<%@ Page Title="About Us - LensLink" Language="C#" MasterPageFile="~/site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="LensLink_2.User.About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        :root {
            --primary-color: #ff4c29;   /* orange accent */
            --secondary-color: #e84325; /* darker orange for hover */
            --light-bg: #121212;        /* page background */
            --card-bg: #181818;         /* section/card background */
            --border-color: #2c2c2c;    /* subtle border */
            --dark-text: #ddd;          /* main text */
            --muted-text: #bbb;         /* muted text */
        }

        body {
            background-color: var(--light-bg) !important;
            color: var(--dark-text) !important;
        }

        /* HERO SECTION */
        .about-hero {
            background: linear-gradient(rgba(0,0,0,0.75), rgba(0,0,0,0.75)),
                        url('https://images.unsplash.com/photo-1507525428034-b723cf961d3e?ixlib=rb-4.0.3&auto=format&fit=crop&w=1600&q=80') center/cover no-repeat;
            color: #fff;
            text-align: center;
            padding: 8rem 2rem;
        }
        .about-hero h1 {
            font-size: 3.5rem;
            margin-bottom: 1rem;
            color: var(--primary-color);
        }
        .about-hero p {
            font-size: 1.3rem;
            max-width: 700px;
            margin: 0 auto;
            color: var(--dark-text);
        }

        /* OUR STORY SECTION */
        .about-section {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 2rem;
            align-items: center;
            padding: 4rem 2rem;
            max-width: 1200px;
            margin: auto;
            background: var(--card-bg);
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.6);
        }
        .about-section img {
            width: 100%;
            border-radius: 10px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.4);
        }
        .about-text h2 {
            color: var(--primary-color);
            margin-bottom: 1rem;
        }
        .about-text p {
            color: var(--muted-text);
            margin-bottom: 1rem;
        }

        /* VALUES SECTION */
        .values {
            background: var(--card-bg);
            padding: 4rem 2rem;
            text-align: center;
        }
        .values h2 {
            margin-bottom: 2rem;
            color: var(--primary-color);
        }
        .values-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
            gap: 2rem;
            max-width: 1000px;
            margin: auto;
        }
        .value-card {
            background: #222;
            padding: 2rem;
            border-radius: 10px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.6);
            color: var(--dark-text);
        }
        .value-card h3 { 
            color: var(--primary-color); 
            margin-bottom: 0.5rem; 
        }
        .value-card p {
            color: var(--muted-text);
        }

        /* RESPONSIVE DESIGN */
        @media (max-width: 768px) {
            .about-section {
                grid-template-columns: 1fr;
                text-align: center;
            }
            .about-hero h1 {
                font-size: 2.5rem;
            }
            .about-hero p {
                font-size: 1.1rem;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- HERO -->
    <section class="about-hero">
        <h1>About LensLink</h1>
        <p>Connecting talented photographers with clients who need their creativity. We bridge art, technology, and community.</p>
    </section>

    <!-- COMPANY STORY -->
    <section class="about-section">
        <div class="about-text">
            <h2>Our Story</h2>
            <p>LensLink was founded with one vision: to create a seamless platform where clients can discover and connect with skilled photographers. Whether it's weddings, events, portraits, or commercial work, our goal is to make hiring photographers simple, transparent, and reliable.</p>
            <p>Over the years, we've helped hundreds of clients capture their special moments while giving photographers the opportunities they deserve.</p>
        </div>
        <div>
            <img src="https://images.unsplash.com/photo-1519681393784-d120267933ba?ixlib=rb-4.0.3&auto=format&fit=crop&w=1200&q=80" alt="Our Story" />
        </div>
    </section>

    <!-- VALUES -->
    <section class="values">
        <h2>Our Mission & Values</h2>
        <div class="values-grid">
            <div class="value-card">
                <h3>🎯 Mission</h3>
                <p>To empower photographers and make professional photography accessible to everyone.</p>
            </div>
            <div class="value-card">
                <h3>🤝 Community</h3>
                <p>We believe in collaboration, respect, and building long-lasting connections between clients and photographers.</p>
            </div>
            <div class="value-card">
                <h3>🚀 Innovation</h3>
                <p>We embrace technology to simplify bookings, payments, and communication in one modern platform.</p>
            </div>
        </div>
    </section>

</asp:Content>
