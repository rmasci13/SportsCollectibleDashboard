// Call the required Google Charts packages
google.charts.load('current', { 'packages': ['corechart'] });

// Call the functions to draw the charts, only calling function if that specific div exists on page
google.charts.setOnLoadCallback(() => {
    if (document.getElementById('static-chart-div')) {
        drawStaticChart();
    }
    if (document.getElementById('num-shop-sale-chart-div')) {
        drawNumShopSalesChart();
    }
    if (document.getElementById('customer-total-purchase-chart-div')) {
        drawCustomerTotalPurchasesChart();
    }
    if (document.getElementById('average-price-by-sport-chart-div')) {
        drawAveragePriceBySportChart();
    }
});

// Function to draw a static chart
function drawStaticChart() {
    // Create the data table
    var data = google.visualization.arrayToDataTable([
        ['Collectible', 'Sale Price'],
        ['1932 Babe Ruth "Called Shot" Jersey', 24.1],
        ['2007 Michael Jordan - Kobe Bryant Card', 12.9],
        ['1952 Topps Mickey Mantle Card', 12.6],
        ['1998 Michael Jordan NBA Finals Jersey', 10.1],
        ['Diego Maradona "Hand of God" Jersey', 9.3],
        ['The Olympic Games Manifesto', 8.8],
        ['Lionel Messi Set of Six World Cup Jerseys', 7.8],
        ['Honus Wagner T-206 Baseball Card', 7.25],
        ['1914 Babe Ruth Rookie Card', 7.2],
        ['Kobe Bryant 1996-1997 Lakers Jersey', 7.0]
    ]);

    // Set chart options
    var staticOptions = {
        title: 'Top 10 Most Expensive Sports Collectibles Ever Sold',
        titleTextStyle: {
            bold: true,
            fontSize: 50
        },
        width: 2000,
        height: 1000,
        hAxis: {
            title: 'Collectible',
            titleTextStyle: {
                italic: false,
                bold: true
            }
        },
        vAxis: {
            title: 'Sale Price in Millions USD',
            titleTextStyle: {
                italic: false,
                bold: true
            },
            ticks: [0, 2, 4, 6, 8, 10, 12, 14, 16, 18, 20, 22, 24, 26]
        }
    };

    // Instantiate and draw the chart
    var staticChart = new google.visualization.ColumnChart(document.getElementById('static-chart-div'));
    staticChart.draw(data, staticOptions);
}

// Function to draw spNumShopSales chart
function drawNumShopSalesChart() {
    // Create the data table
    var shopSaleData = new google.visualization.DataTable();
    shopSaleData.addColumn('string', 'Shop Name');
    shopSaleData.addColumn('number', 'Number of Sales');

    // Get chart data from the hidden div
    var x = document.getElementById('numShopSaleData').textContent.trim();;
    if (x === '') {
        console.log('No data found in ChartData div');
        return;
    }
    // Remove the trailing comma
    x = x.slice(0, -1);

    // Replace double quotes with !, single quotes with ~, then switch ~ to " and ! to '
    var z = x.replace(/"/g, "!");
    x = z.replace(/'/g, "~");
    z = x.replace(/~/g, '"');
    x = z.replace(/!/g, "'");

    // Parse the data
    var myChartData = JSON.parse('[' + x + ']');
    console.log(myChartData);

    // Add the data to the DataTable
    shopSaleData.addRows(myChartData);

    // Set chart options
    var shopSaleOptions = {
        backgroundColor: 'transparent',
        width: 750,
        height: 750,
        hAxis: {
            gridlines: {
                color: 'black'
            },
            title: 'Number of Sales',
            titleTextStyle: {
                italic: false,
                bold: true
            }
        },
        vAxis: {
            title: 'Shop Name',
            titleTextStyle: {
                italic: false,
                bold: true
            }
        }
    };

    // Instantiate and draw the chart
    var barChart = new google.visualization.BarChart(document.getElementById('num-shop-sale-chart-div'));
    barChart.draw(shopSaleData, shopSaleOptions);
}

// Function to draw spCustomerTotalPurchases chart
function drawCustomerTotalPurchasesChart() {
    // Create the data table
    var customerPurchaseData = new google.visualization.DataTable();
    customerPurchaseData.addColumn('number', 'Number of Purchases');
    customerPurchaseData.addColumn('number', 'Total of Purchases');
    customerPurchaseData.addColumn({ type: 'string', role: 'annotation' });

    // Get chart data from the hidden div
    var x = document.getElementById('customerTotalPurchaseData').textContent.trim();;
    if (x === '') {
        console.log('No data found in ChartData div');
        return;
    }
    // Remove the trailing comma
    x = x.slice(0, -1);

    // Replace double quotes with !, single quotes with ~, then switch ~ to " and ! to '
    var z = x.replace(/"/g, "!");
    x = z.replace(/'/g, "~");
    z = x.replace(/~/g, '"');
    x = z.replace(/!/g, "'");

    // Parse the data
    var myChartData = JSON.parse('[' + x + ']');
    console.log(myChartData);

    // Add the data to the DataTable
    customerPurchaseData.addRows(myChartData);

    // Set chart options
    var customerPurchaseOptions = {
        backgroundColor: 'transparent',
        width: 900,
        height: 900,
        legend: 'none',
        hAxis: {
            gridlines: {
                color: 'black'
            },
            title: 'Number of Purchases',
            titleTextStyle: {
                italic: false,
                bold: true
            }
        },
        vAxis: {
            gridlines: {
                color: 'black'
            },
            title: 'Total Amount Purchased in USD',
            titleTextStyle: {
                italic: false,
                bold: true
            }
        }
    };

    // Instantiate and draw the chart
    var scatterChart = new google.visualization.ScatterChart(document.getElementById('customer-total-purchase-chart-div'));
    scatterChart.draw(customerPurchaseData, customerPurchaseOptions);
}

// Function to draw spAveragePriceBySport with parameters chart
function drawAveragePriceBySportChart() {
    // Create the data table
    var averagePriceData = new google.visualization.DataTable();
    averagePriceData.addColumn('string', 'Collectible Type');
    averagePriceData.addColumn('number', 'Average Price');

    // Get chart data from the hidden div
    var x = document.getElementById('averagePriceBySportData').textContent.trim();;
    if (x === '') {
        console.log('No data found in ChartData div');
        return;
    }
    // Remove the trailing comma
    x = x.slice(0, -1);

    // Replace double quotes with !, single quotes with ~, then switch ~ to " and ! to '
    var z = x.replace(/"/g, "!");
    x = z.replace(/'/g, "~");
    z = x.replace(/~/g, '"');
    x = z.replace(/!/g, "'");

    // Parse the data
    var myChartData = JSON.parse('[' + x + ']');
    console.log(myChartData);

    // Add the data to the DataTable
    averagePriceData.addRows(myChartData);

    // Set chart options
    var averagePriceOptions = {
        backgroundColor: 'transparent',
        width: 750,
        height: 750,
        hAxis: {
            gridlines: {
                color: 'black'
            },
            title: 'Collectible Type',
            titleTextStyle: {
                italic: false,
                bold: true
            }
        },
        vAxis: {
            gridlines: {
                color: 'black'
            },
            title: 'Average Price in USD',
            titleTextStyle: {
                italic: false,
                bold: true
            },
            minValue: 0
        }
    };

    // Instantiate and draw the chart
    var columnChart = new google.visualization.ColumnChart(document.getElementById('average-price-by-sport-chart-div'));
    columnChart.draw(averagePriceData, averagePriceOptions);
}