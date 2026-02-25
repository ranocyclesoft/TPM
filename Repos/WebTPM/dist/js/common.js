!function ($) {
    $.common = {
        doClearTable: function () {
            $('#datatable').DataTable();

            //Buttons examples
            var table = $('#datatable-buttons').DataTable({
                lengthChange: false,
                buttons: ['copy', 'excel', 'pdf']
            });

            table.buttons().container()
                .appendTo('#datatable-buttons_wrapper .col-md-6:eq(0)');
        },
        SetSwitcheryState: function () {
            // init the change all handler
            var changeCheckbox = document.querySelector('.js-switch');

            // attach the change event.
            changeCheckbox.onchange = function () {
                if (changeCheckbox.checked) {
                    var elems = Array.prototype.slice.call(document.querySelectorAll('.js-switch-child'));

                    elems.forEach(function (checkboxelement) {
                        var special = checkboxelement;
                        // $(special).attr("checked", true);
                        special.checked = true;
                        if (typeof Event === 'function' || !document.fireEvent) {
                            var event = document.createEvent('HTMLEvents');
                            event.initEvent('change', true, true);
                            special.dispatchEvent(event);
                        } else {
                            special.fireEvent('onchange');
                        }
                    });
                }
                else {
                    var elems = Array.prototype.slice.call(document.querySelectorAll('.js-switch-child'));

                    elems.forEach(function (checkboxelement) {
                        var special = checkboxelement;
                        //$(special).attr("checked", false);
                        special.checked = false;
                        if (typeof Event === 'function' || !document.fireEvent) {
                            var event = document.createEvent('HTMLEvents');
                            event.initEvent('change', true, true);
                            special.dispatchEvent(event);
                        } else {
                            special.fireEvent('onchange');
                        }
                    });
                }
            };
        }, 
        formatDate: function (date) { 
            var d = new Date(date),
                month = '' + (d.getMonth() + 1),
                day = '' + d.getDate(),
                year = d.getFullYear(),
                hour = d.getHours(),
                minute = d.getMinutes(),
                second = d.getSeconds();


            if (month.length < 2)
                month = '0' + month;
            if (day.length < 2)
                day = '0' + day;

            return [year, month, day].join('-') + ':' + hour + ':' + minute + ':' + second;
        },
        getDate: function () { 
            var d = new Date(),
                month = '' + (d.getMonth() + 1),
                day = '' + d.getDate(),
                year = d.getFullYear(),
                hour = d.getHours(),
                minute = d.getMinutes(),
                second = d.getSeconds();


            if (month.length < 2)
                month = '0' + month;
            if (day.length < 2)
                day = '0' + day;

            return [year, month, day].join('-') + ':' + hour + ':' + minute + ':' + second;
        },
        isNumberKey: function (evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        },
        Counter: function(options){
            var timer; 
            var seconds = options.seconds || 10;
            var onUpdateStatus = options.onUpdateStatus || function() {};
            var onCounterEnd = options.onCounterEnd || function() {};
            var onCounterStart = options.onCounterStart || function() {};

            function decrementCounter() {
                onUpdateStatus(seconds);
                if (seconds === 0) {
                    stopCounter();
                    onCounterEnd();
                    return;
                } 
            };

            function startCounter() {
                onCounterStart();
                clearInterval(timer);
                timer = 0;
                decrementCounter();
                timer = setInterval(decrementCounter, 1000);
            };

            function stopCounter() {
                clearInterval(timer);
            };

            return {
                start : function() {
                    startCounter();
                },
                stop : function() {
                    stopCounter();
                }
            }
        },
        formatCurrency: function (text) {
            // Remove any existing formatting characters like commas or currency symbols
            var rawValue = text.value.replace(/[^0-9.-]/g, '');

            // Try to parse the value as a number
            var numericValue = parseFloat(rawValue);

            if (!isNaN(numericValue)) {
                // Format the number to currency string, e.g., using "en-US" culture
                // The "C2" format specifier formats as currency with 2 decimal places
                // Note: JavaScript's toLocaleString handles culture-specific formatting
                text.value = numericValue.toLocaleString('en-US');
            }
        }
    }
}(window.jQuery);