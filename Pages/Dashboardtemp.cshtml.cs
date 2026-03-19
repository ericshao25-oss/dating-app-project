/*
@page
@model MyPersonalSite.Pages.DashboardModel
@{
    ViewData["Title"] = "Dashboard";
}

<div class="dashboard-container">
    <header class="dashboard-header">
        <h1>Welcome to Your Dashboard</h1>
        <p>Here’s what’s happening at a glance.</p>
    </header>

    <section class="dashboard-section">
        <button id="toggle-btn">Toggle</button>
        <div class="card">
            <h2>Usage Summary</h2>
            <p>Requests Today: <strong>1,234</strong></p>
            <p>Monthly Usage: <strong>47,000 tokens</strong></p>
        </div>

        <div class="card">
            <h2>Account Status</h2>
            <p>Status: <span class="status-active">Active</span></p>
            <p>Plan: <strong>Pro</strong></p>
        </div>

        <div class="card">
            <h2>Quick Links</h2>
            <ul>
                <li><a href="#">API Keys</a></li>
                <li><a href="#">Billing</a></li>
                <li><a href="#">Settings</a></li>
            </ul>
        </div>
    </section>
</div>

@section Scripts {
    <script>
        $(document).ready(function() {
            $("#toggle-btn").on("click", function() {
                $(".card").toggle();
            });

            $(".card").on("click", function() {
                alert("You clicked a card!");
            });
        });
    </script>
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyPersonalSite.Pages
{
    public class DashboardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}

.dashboard-container {
        max-width: 1000px;
        margin: auto;
        padding: 2rem;
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
    }

    .dashboard-header {
        text-align: center;
        margin-bottom: 2rem;
    }

    .dashboard-header h1 {
        font-size: 2rem;
        margin-bottom: 0.5rem;
    }

    .dashboard-section {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
        gap: 1.5rem;
    }

    .card {
        background-color: #f9f9f9;
        border-radius: 8px;
        padding: 1.5rem;
        box-shadow: 0 2px 6px rgba(0,0,0,0.05);
        transition: transform 0.2s;
    }

    .card:hover {
        transform: translateY(-4px);
    }

    .card h2 {
        font-size: 1.2rem;
        margin-bottom: 0.75rem;
    }

    .status-active {
        color: green;
        font-weight: bold;
    }

    a {
        color: #0366d6;
        text-decoration: none;
    }

    a:hover {
        text-decoration: underline;
    }

@page
@model PrivacyModel
@{
    ViewData["Title"] = "Privacy Policy";
}
<h1>@ViewData["Title"]</h1>

<p>Use this page to detail your site's privacy policy.</p>

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyPersonalSite.Pages;

public class PrivacyModel : PageModel
{
    private readonly ILogger<PrivacyModel> _logger;

    public PrivacyModel(ILogger<PrivacyModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
    }
}


*/