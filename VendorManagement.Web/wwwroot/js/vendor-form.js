$(document).ready(function () {
    $("#vendorForm").submit(function () {
        if ($("[name='VendorName']").val() === "") {
            alert("Vendor Name required!");
            return false;
        }
        return true;
    });
});