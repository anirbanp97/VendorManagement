$(document).ready(function () {
    // Search button click
    $("#btnSearch").click(function () {
        var formData = $("#searchForm").serialize();
        $.post("/Vendor/Search", formData, function (result) {
            $("#vendorListContainer").html(result);
        });
    });

    // Delete vendor
    $(document).on("click", ".btn-delete", function () {
        if (!confirm("Are you sure to delete this vendor?")) return;

        var id = $(this).data("id");
        $.post("/Vendor/Delete/" + id, function (res) {
            alert(res.message);
            $("#btnSearch").click(); // refresh list
        });
    });
});