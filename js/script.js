// ==========================
// Splash Screen
// ==========================
const splash = document.getElementById("splash");
const mainContent = document.getElementById("mainContent");
const loadingText = document.getElementById("loadingText");

// ==========================
// Base da API
// ==========================
const apiBase = "http://localhost:5027/api/youtube"; // ajuste conforme sua API
let localVideos = []; // Armazena vídeos carregados do banco

// ==========================
// Elementos da página
// ==========================
const searchBtn = document.getElementById("searchBtn");
const queryInput = document.getElementById("query");
const searchResults = document.getElementById("searchResults");

const addVideoBtn = document.getElementById("addVideoBtn");
const manualTitle = document.getElementById("manualTitle");
const manualDesc = document.getElementById("manualDesc");
const manualUrl = document.getElementById("manualUrl");

const loadLocalBtn = document.getElementById("loadLocal");
const localResults = document.getElementById("localResults");

const playerModal = document.getElementById("playerModal");
const closeModal = document.getElementById("closeModal");
const videoPlayer = document.getElementById("videoPlayer");

// ==========================
// Funções do Modal
// ==========================
function openVideoModal(youtubeId) {
    videoPlayer.src = `https://www.youtube.com/embed/${youtubeId}?rel=0&modestbranding=1`;
    playerModal.style.display = "block";
}

closeModal.addEventListener("click", () => {
    videoPlayer.src = "";
    playerModal.style.display = "none";
});

// ==========================
// Extrair ID do YouTube
// ==========================
function extrairIdYoutube(url) {
    const regExp = /^.*(youtu\.be\/|v\/|watch\?v=|&v=)([^#&?]*).*/;
    const match = url.match(regExp);
    return (match && match[2].length === 11) ? match[2] : url.length === 11 ? url : null;
}

manualUrl.addEventListener("input", () => {
    const id = extrairIdYoutube(manualUrl.value);
    if (id) manualUrl.value = id;
});

// ==========================
// Renderiza vídeos
// ==========================
function renderVideos(videos, container) {
    container.innerHTML = videos.length ? videos.map(v => `
        <div class="video-card">
            <img src="${v.thumbnailUrl}" alt="${v.titulo}" onclick="openVideoModal('${v.youTubeId}')">
            <div class="info" onclick="openVideoModal('${v.youTubeId}')">
                <h3>${v.titulo}</h3>
                <p>${v.descricao}</p>
            </div>
            <button class="delete-btn" onclick="deletarVideo('${v.youTubeId}', event)">&#8942;</button>
        </div>
    `).join("") : "<p>Nenhum vídeo encontrado.</p>";
}

// ==========================
// Listar vídeos locais
// ==========================
async function listarVideosLocais() {
    try {
        const res = await fetch(`${apiBase}/local`);
        const videos = await res.json();
        localVideos = videos; // salva localmente
        renderVideos(videos, localResults);
    } catch (err) {
        console.error(err);
        localResults.innerHTML = "<p>Erro ao carregar vídeos locais.</p>";
    }
}

// ==========================
// Adicionar vídeo manual
// ==========================
addVideoBtn.addEventListener("click", async () => {
    const videoId = extrairIdYoutube(manualUrl.value);
    if (!videoId) return alert("ID ou URL inválido");

    const dto = {
        youTubeId: videoId,
        titulo: manualTitle.value,
        descricao: manualDesc.value,
        thumbnailUrl: `https://img.youtube.com/vi/${videoId}/hqdefault.jpg`
    };

    try {
        const res = await fetch(`${apiBase}/add`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(dto)
        });
        if (!res.ok) throw new Error(await res.text());

        manualTitle.value = "";
        manualDesc.value = "";
        manualUrl.value = "";
        listarVideosLocais();
    } catch (err) {
        console.error(err);
        alert("Erro ao adicionar vídeo.");
    }
});

// ==========================
// Pesquisar vídeos locais
// ==========================
searchBtn.addEventListener("click", () => {
    const q = queryInput.value.trim().toLowerCase();
    if (!q) {
        renderVideos(localVideos, searchResults);
        return;
    }

    const filtered = localVideos.filter(v => v.titulo.toLowerCase().includes(q));
    renderVideos(filtered, searchResults);
});

// ==========================
// Deletar vídeo
// ==========================
function deletarVideo(youTubeId, event) {
    event.stopPropagation();
    if (!confirm("Deseja realmente deletar este vídeo?")) return;

    fetch(`${apiBase}/delete/${youTubeId}`, { method: "DELETE" })
        .then(res => {
            if (!res.ok) throw new Error("Vídeo não encontrado");
            listarVideosLocais();
        })
        .catch(err => {
            console.error(err);
            alert("Erro ao deletar vídeo.");
        });
}

// ==========================
// Splash Screen
// ==========================
function checkAPI() {
    fetch(`${apiBase}/local`)
        .then(res => {
            if(!res.ok) throw new Error("API não respondeu");
            return res.json();
        })
        .then(() => {
            splash.style.transition = "opacity 0.6s";
            splash.style.opacity = 0;
            setTimeout(() => {
                splash.style.display = "none";
                mainContent.style.display = "block";
            }, 600);
        })
        .catch(err => {
            console.error(err);
            loadingText.textContent = "Erro ao conectar à API. Tentando novamente...";
            setTimeout(checkAPI, 2000);
        });
}

// ==========================
// Inicialização
// ==========================
loadLocalBtn.addEventListener("click", listarVideosLocais);

document.addEventListener("DOMContentLoaded", () => {
    checkAPI();
    listarVideosLocais();
});
