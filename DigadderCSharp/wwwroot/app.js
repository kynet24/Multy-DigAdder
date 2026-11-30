document.getElementById('sendBtn').addEventListener('click', async () => {
    const name = document.getElementById('nameInput').value;
    const resultText = document.getElementById('resultText');

    // Отправляем GET-запрос на наш C#-бэкенд
    const response = await fetch(`/api/hello?rudis=${encodeURIComponent(name)}`);
    const data = await response.json();

    // Выводим ответ на страницу
    resultText.textContent = `${data.message} (Время сервера: ${data.serverTime})`;
});
