// Scroll to Top Button Functionality
(function() {
    'use strict';
    
    let scrollHandler = null;
    let initialized = false;
    
    function initScrollToTop() {
        // Prevent multiple initializations
        if (initialized) return;
        
        const scrollToTopBtn = document.getElementById('scrollToTopBtn');
        
        if (!scrollToTopBtn) {
            // Retry after a short delay if element not found (for Angular apps)
            setTimeout(initScrollToTop, 200);
            return;
        }
        
        initialized = true;
        
        // Function to show/hide button based on scroll position
        function toggleScrollButton() {
            const scrollPosition = window.pageYOffset || document.documentElement.scrollTop;
            
            if (scrollPosition > 300) {
                // Show button
                scrollToTopBtn.classList.remove('opacity-0', 'pointer-events-none');
                scrollToTopBtn.classList.add('opacity-100');
            } else {
                // Hide button
                scrollToTopBtn.classList.add('opacity-0', 'pointer-events-none');
                scrollToTopBtn.classList.remove('opacity-100');
            }
        }
        
        // Show/hide button on scroll
        scrollHandler = function() {
            toggleScrollButton();
        };
        window.addEventListener('scroll', scrollHandler, { passive: true });
        
        // Scroll to top when button is clicked
        scrollToTopBtn.addEventListener('click', function(e) {
            e.preventDefault();
            window.scrollTo({
                top: 0,
                behavior: 'smooth'
            });
        });
        
        // Initial check
        toggleScrollButton();
    }
    
    // Multiple initialization strategies for Angular apps
    function tryInit() {
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', initScrollToTop);
        } else {
            initScrollToTop();
        }
        
        // Also try after a delay for Angular component rendering
        setTimeout(initScrollToTop, 500);
        setTimeout(initScrollToTop, 1000);
    }
    
    tryInit();
    
    // Watch for Angular component changes using MutationObserver
    if (typeof MutationObserver !== 'undefined') {
        const observer = new MutationObserver(function(mutations) {
            if (!initialized) {
                initScrollToTop();
            }
        });
        
        observer.observe(document.body, {
            childList: true,
            subtree: true
        });
    }
})();

