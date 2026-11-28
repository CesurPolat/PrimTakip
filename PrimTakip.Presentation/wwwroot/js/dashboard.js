const productionTrend = document.getElementById('production-trend');
const departmentProduction = document.getElementById('department-production');
const numberFormat = new Intl.NumberFormat('tr-TR');

new Chart(productionTrend, {
    type: 'line',
    data: {
        labels: JSON.parse(productionTrend.dataset.labels),
        datasets: [{
            label: 'Net üretim',
            data: JSON.parse(productionTrend.dataset.quantities),
            borderColor: '#148075',
            backgroundColor: 'rgba(20, 128, 117, 0.10)',
            borderWidth: 2.5,
            pointRadius: 3,
            pointHoverRadius: 5,
            pointBackgroundColor: '#ffffff',
            pointBorderColor: '#148075',
            pointBorderWidth: 2,
            tension: 0.28,
            fill: true
        }]
    },
    options: {
        responsive: true,
        maintainAspectRatio: false,
        animation: false,
        plugins: {
            legend: { display: false },
            tooltip: {
                callbacks: { label: item => numberFormat.format(item.parsed.y) + ' adet' }
            }
        },
        scales: {
            x: { grid: { display: false }, ticks: { color: '#526274', maxRotation: 0, autoSkipPadding: 12 } },
            y: {
                beginAtZero: true,
                border: { display: false },
                grid: { color: '#e8eef2' },
                ticks: { color: '#526274', maxTicksLimit: 5, callback: value => numberFormat.format(value) }
            }
        }
    }
});

if (departmentProduction) {
    const legendColors = Array.from(document.querySelectorAll('.department-legend .legend-dot'),
        dot => window.getComputedStyle(dot).backgroundColor);

    new Chart(departmentProduction, {
        type: 'doughnut',
        data: {
            labels: JSON.parse(departmentProduction.dataset.labels),
            datasets: [{
                data: JSON.parse(departmentProduction.dataset.quantities),
                backgroundColor: legendColors,
                borderWidth: 0
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            animation: false,
            cutout: '74%',
            plugins: {
                legend: { display: false },
                tooltip: {
                    callbacks: { label: item => item.label + ' · ' + numberFormat.format(item.parsed) + ' adet' }
                }
            }
        }
    });
}
