function upload() {
    var token = localStorage.getItem("token");

    var formData = new FormData();
    formData.append("DocumentType", document.getElementById("docType").value);
    formData.append("file", document.getElementById("file").files[0]);

    fetch("/api/document/upload", {
        method: "POST",
        headers: {
            "Authorization": "Bearer " + token
        },
        body: formData
    })
        .then(res => res.ok ? res.text() : Promise.reject())
        .then(() => {
            document.getElementById("result").innerText =
                "Document uploaded successfully";
        })
        .catch(() => {
            document.getElementById("result").innerText =
                "Upload failed";
        });
}
