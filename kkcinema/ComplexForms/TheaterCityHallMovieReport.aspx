<%@ Page Title="Theater City Hall Movie Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHallMovieReport.aspx.cs" Inherits="kkcinema.TheaterCityHallMovieReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>Theater City Hall Movie Report</h2>
        <hr />

        <!-- Filter Section -->
        <div class="card mb-4">
            <div class="card-header">
                <h5>Filter Options</h5>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-8">
                        <div class="mb-3">
                            <label class="form-label">Select Theater, City & Hall: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- Select Hall --" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">&nbsp;</label>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary w-100" OnClick="btnSearch_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Results Section -->
        <asp:Panel ID="pnlResults" runat="server" Visible="false">
            <div class="card mb-4">
                <div class="card-header">
                    <h5>Showtime Chart</h5>
                </div>
                <div class="card-body">
                    <div style="height: 340px;">
                        <canvas id="hallMovieChart"></canvas>
                    </div>
                    <small class="text-muted">Shows number of showtimes available for each movie in the selected hall.</small>
                </div>
            </div>

            <div class="card">
                <div class="card-header">
                    <h5>Report Results</h5>
                </div>
                <div class="card-body">
                    <asp:Label ID="lblResultCount" runat="server" CssClass="mb-3 d-block text-muted"></asp:Label>
                    <div style="overflow-x: auto;">
                        <asp:GridView ID="gvHallMovies" runat="server" CssClass="table table-striped table-hover"
                            AutoGenerateColumns="false" GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="theater_id" HeaderText="Theater ID" ItemStyle-Width="90px" />
                                <asp:BoundField DataField="theater_name" HeaderText="Theater Name" ItemStyle-Width="150px" />
                                <asp:BoundField DataField="city_location" HeaderText="City" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="hall_id" HeaderText="Hall ID" ItemStyle-Width="70px" />
                                <asp:BoundField DataField="hall_name" HeaderText="Hall Name" ItemStyle-Width="120px" />
                                <asp:BoundField DataField="hall_capacity" HeaderText="Capacity" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="showtime_id" HeaderText="Showtime ID" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="show_date" HeaderText="Show Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="show_time" HeaderText="Show Time" ItemStyle-Width="90px" />
                                <asp:BoundField DataField="ticket_price" HeaderText="Ticket Price" DataFormatString="{0:C2}" ItemStyle-Width="110px" />
                                <asp:BoundField DataField="show_status" HeaderText="Status" ItemStyle-Width="90px" />
                                <asp:BoundField DataField="movie_id" HeaderText="Movie ID" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="title" HeaderText="Movie Title" ItemStyle-Width="180px" />
                                <asp:BoundField DataField="genre" HeaderText="Genre" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="language" HeaderText="Language" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="duration" HeaderText="Duration (min)" ItemStyle-Width="100px" />
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="alert alert-info">No showtimes found for the selected hall.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- No Selection Message -->
        <asp:Panel ID="pnlNoSelection" runat="server" Visible="true">
            <div class="alert alert-info" role="alert">
                <strong>Select a hall and click Search</strong> to view all movies and showtimes in that hall.
            </div>
        </asp:Panel>

        <!-- Error Message -->
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false"></asp:Label>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script type="text/javascript">
        var hallMovieChartInstance;

        function renderHallMovieChart(labels, counts) {
            var canvas = document.getElementById("hallMovieChart");
            if (!canvas || typeof Chart === "undefined") {
                return;
            }

            if (hallMovieChartInstance) {
                hallMovieChartInstance.destroy();
            }

            hallMovieChartInstance = new Chart(canvas, {
                type: "bar",
                data: {
                    labels: labels,
                    datasets: [{
                        label: "Showtimes",
                        data: counts,
                        backgroundColor: "rgba(245, 197, 24, 0.72)",
                        borderColor: "rgba(245, 197, 24, 1)",
                        borderWidth: 1,
                        borderRadius: 4
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: false
                        },
                        title: {
                            display: true,
                            text: "Showtimes by Movie",
                            color: "#f5c518"
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                precision: 0,
                                color: "#d8d8d8"
                            },
                            grid: {
                                color: "rgba(255, 255, 255, 0.08)"
                            }
                        },
                        x: {
                            ticks: {
                                color: "#d8d8d8"
                            },
                            grid: {
                                display: false
                            }
                        }
                    }
                }
            });
        }
    </script>
</asp:Content>
