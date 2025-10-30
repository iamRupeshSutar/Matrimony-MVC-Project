<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

// stepper.js
$(function () {
    
    const routes = [
        'personaldetail',
        'familylifestyle',
        'religionastrology',
        'partnerpreferences',
        'contactcareer'
    ];
    
    const path = window.location.pathname.toLowerCase();
    const current = routes.findIndex(r => path.indexOf(r) !== -1);

    $('.stepper-nav li').each(function (i) {
        if (i === current) {
            $(this).addClass('active');
        } else if (i < current) {
            $(this).addClass('completed');   
        }
    });
});

