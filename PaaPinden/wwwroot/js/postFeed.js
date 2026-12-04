// Åbn feedet ved det opslag, brugeren klikkede på.
window.scrollToPost = function (container, postId) {
    const post = container.querySelector('#feed-post-' + postId);
    if (!post) return;
    // Gør det muligt at placere også det sidste opslag øverst.
    container.style.paddingBottom = '16px';
    const last = container.lastElementChild;
    if (last) {
        container.style.paddingBottom = Math.max(16, container.clientHeight - last.offsetHeight) + 'px';
    }
    container.focus({ preventScroll: true });
    container.scrollTop = post.getBoundingClientRect().top - container.getBoundingClientRect().top + container.scrollTop - 16;
};
