let timer;

// Enter'a basmadan canlı arama
$("#searchInput").on("keyup", function () {
    clearTimeout(timer);
    timer = setTimeout(() => loadBookings(1), 300);
});

// Pagination ajax click
$(document).on("click", ".booking-page", function () {
    let page = $(this).data("page");
    loadBookings(page);
});

function loadBookings(page) {
    let search = $("#searchInput").val();

    $.ajax({
        url: `/Booking/GetPaged?page=${page}&search=${search}`,
        type: "GET",
        success: function (data) {
            $("#booking-results").html($(data).find("#booking-results").html());
        }
    });
}