document.querySelectorAll('input[type="file"]').forEach(function (input) {
	input.addEventListener('change', function () {
		var target_id = this.getAttribute('data-target');
		var display_element = document.getElementById(target_id);

		if (!display_element) return;

		var files = this.files;

		if (files.length > 0) {
			var result = "Secilen dosyalar:";
			for (var i = 0; i < files.length; i++) {
				result += " " + files[i].name;
			}
			display_element.textContent = result;
		} else {
			display_element.textContent = "Dosya secilmedi.";
		}
	});
});
