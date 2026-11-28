const productionTrend = document.getElementById('production-trend');
const numberFormat = new Intl.NumberFormat('tr-TR');

new Chart(productionTrend, {
    type: 'line',
    data: {
        labels: productionTrend.dataset.dayLabels.split('|'),
        datasets: [{
            label: 'Net üretim',
            data: [9460, 10240, 9820, 11480, 10770, 11830, 12860],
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
                suggestedMin: 8000,
                border: { display: false },
                grid: { color: '#e8eef2' },
                ticks: { color: '#526274', maxTicksLimit: 5, callback: value => numberFormat.format(value) }
            }
        }
    }
});
