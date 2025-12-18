// Sidebar toggle
var HomeLayoutSidebar = document.getElementById("HomeLayoutSidebar");
var HomeLayoutOverlay = document.getElementById("HomeLayoutOverlay");

function HomeLayoutOpenSidebar() {
    HomeLayoutSidebar.style.display = 'block';
    HomeLayoutOverlay.style.display = 'block';
}

function HomeLayoutCloseSidebar() {
    HomeLayoutSidebar.style.display = 'none';
    HomeLayoutOverlay.style.display = 'none';
}