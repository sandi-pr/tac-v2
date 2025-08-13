$(document).ready(function () {
    $('.top-right-button ').click(function (ob) {
        if ($(this).hasClass('active')) {
            $(this).removeClass('active');
        }
        else {
            $('.top-right-button ').removeClass('active');
            $(this).addClass('active');
            console.log(this);
        }

    });


    $('.left-nav-item').click(function (ob) {
        console.log(this);
        if ($(this).hasClass('active')) {
            $(this).removeClass('active');
        }
        else {
            $(this).addClass('active');
        }
        ob.stopPropagation();
    });
});