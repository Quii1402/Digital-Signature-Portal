
//function formatDate(dateStr) {
//    const inputDate = new Date(dateStr);
//    if (isNaN(inputDate)) return '24.03.25'; // fallback nếu sai định dạng
//    const day = String(inputDate.getDate()).padStart(2, '0');
//    const month = String(inputDate.getMonth() + 1).padStart(2, '0');
//    const year = String(inputDate.getFullYear()).slice(-2);
//    return `${day}.${month}.${year}`;
//}

//function updateSeal() {

//    const lastNameInput = document.getElementById('lastName');
//    const datePicker = document.getElementById('datePicker');
//    const firstNameInput = document.getElementById('firstName');
//    const sealText = document.getElementById('sealText');



//    const last = lastNameInput.value || 'Tanaka';
//    const rawDate = datePicker.value;
//    const date = rawDate ? formatDate(rawDate) : '24.03.25';
//    const first = firstNameInput.value || 'Kei';

//    sealText.innerHTML = `
//                                  <div>${last}</div>
//                                  <div>${date}</div>
//                                  <div>${first}</div>
//                                `;
//}

//lastNameInput.addEventListener('input', updateSeal);
//datePicker.addEventListener('input', updateSeal);
//firstNameInput.addEventListener('input', updateSeal);

//function downloadSeal() {
//    const originalSeal = document.getElementById('seal');

//    // Clone con dấu
//    const clonedSeal = originalSeal.cloneNode(true);
//    clonedSeal.style.position = 'fixed';
//    clonedSeal.style.top = '-10000px'; // Đẩy ra khỏi màn hình
//    document.body.appendChild(clonedSeal);

//    // Chỉnh phần chữ trong bản clone
//    const clonedSealText = clonedSeal.querySelector('.seal-text');
//    clonedSealText.style.marginTop = "-12px"; // Đẩy chữ lên cao hơn
//    // Hoặc có thể dùng transform: translateY
//    // clonedSealText.style.transform = "translateY(-10px)";

//    html2canvas(clonedSeal, {
//        backgroundColor: null,
//        scale: 2,
//        useCORS: true
//    }).then(canvas => {
//        const link = document.createElement('a');
//        link.download = 'con-dau.png';
//        link.href = canvas.toDataURL('image/png');
//        link.click();

//        // Xóa bản sao tạm
//        document.body.removeChild(clonedSeal);
//    }).catch(err => {
//        alert("Lỗi khi tải ảnh con dấu.");
//        console.error(err);
//    });
//}

//// Gọi cập nhật con dấu ban đầu
//updateSeal();




////Chọn EXCEl

