/**
 * Event Create Page - SubEvent Dynamic Management
 * Provides functionality to add/remove sub-events dynamically
 */

(function () {
    'use strict';

    let subEventIndex = 0;

    // Initialize on DOM ready
    document.addEventListener('DOMContentLoaded', function () {
        initializeSubEvents();
        setupEventListeners();
        addInitialSubEvent(); // Add one sub-event by default for better UX
    });

    /**
     * Initialize SubEvents functionality
     */
    function initializeSubEvents() {
        console.log('SubEvents manager initialized');
    }

    /**
     * Setup all event listeners
     */
    function setupEventListeners() {
        // Add SubEvent button
        const addSubEventBtn = document.getElementById('addSubEventBtn');
        if (addSubEventBtn) {
            addSubEventBtn.addEventListener('click', function (e) {
                e.preventDefault();
                addSubEvent();
            });
        }

        // Remove SubEvent buttons (using event delegation)
        const container = document.getElementById('subEventsContainer');
        if (container) {
            container.addEventListener('click', function (e) {
                if (e.target.classList.contains('remove-sub-event') || 
                    e.target.closest('.remove-sub-event')) {
                    e.preventDefault();
                    const button = e.target.classList.contains('remove-sub-event') 
                        ? e.target 
                        : e.target.closest('.remove-sub-event');
                    removeSubEvent(button);
                }
            });
        }

        // Form validation on submit
        const form = document.getElementById('eventForm');
        if (form) {
            form.addEventListener('submit', function (e) {
                if (!validateForm()) {
                    e.preventDefault();
                }
            });
        }
    }

    /**
     * Add a new SubEvent to the form
     */
    function addSubEvent() {
        const template = document.getElementById('subEventTemplate');
        const container = document.getElementById('subEventsContainer');

        if (!template || !container) {
            console.error('Template or container not found');
            return;
        }

        // Clone template content
        let templateContent = template.innerHTML;
        
        // Replace placeholders
        templateContent = templateContent.replace(/\{\{index\}\}/g, subEventIndex);
        templateContent = templateContent.replace(/\{\{number\}\}/g, subEventIndex + 1);

        // Create a temporary element to hold the HTML
        const tempDiv = document.createElement('div');
        tempDiv.innerHTML = templateContent;
        const newSubEvent = tempDiv.firstElementChild;

        // Add animation class
        newSubEvent.style.opacity = '0';
        newSubEvent.style.transform = 'translateY(-20px)';
        
        container.appendChild(newSubEvent);

        // Trigger animation
        setTimeout(() => {
            newSubEvent.style.transition = 'all 0.3s ease';
            newSubEvent.style.opacity = '1';
            newSubEvent.style.transform = 'translateY(0)';
        }, 10);

        subEventIndex++;

        // Update numbering
        updateSubEventNumbers();

        // Scroll to the new sub-event
        setTimeout(() => {
            newSubEvent.scrollIntoView({ behavior: 'smooth', block: 'center' });
        }, 350);

        console.log('SubEvent added:', subEventIndex);
    }

    /**
     * Remove a SubEvent from the form
     */
    function removeSubEvent(button) {
        const subEventCard = button.closest('.sub-event-card');
        
        if (!subEventCard) {
            console.error('SubEvent card not found');
            return;
        }

        // Confirm removal
        if (!confirm('Are you sure you want to remove this sub-event?')) {
            return;
        }

        // Add fade out animation
        subEventCard.style.transition = 'all 0.3s ease';
        subEventCard.style.opacity = '0';
        subEventCard.style.transform = 'translateX(-20px)';

        // Remove after animation
        setTimeout(() => {
            subEventCard.remove();
            updateSubEventNumbers();
            console.log('SubEvent removed');
        }, 300);
    }

    /**
     * Update SubEvent numbering after add/remove
     */
    function updateSubEventNumbers() {
        const subEventCards = document.querySelectorAll('.sub-event-card');
        subEventCards.forEach((card, index) => {
            const numberSpan = card.querySelector('.sub-event-number');
            if (numberSpan) {
                numberSpan.textContent = index + 1;
            }
        });
    }

    /**
     * Add initial SubEvent on page load for better UX
     */
    function addInitialSubEvent() {
        // Only add if container is empty
        const container = document.getElementById('subEventsContainer');
        if (container && container.children.length === 0) {
            addSubEvent();
        }
    }

    /**
     * Validate form before submission
     */
    function validateForm() {
        let isValid = true;
        const errors = [];

        // Check Event Title
        const title = document.querySelector('input[name="Title"]');
        if (title && !title.value.trim()) {
            errors.push('Event title is required');
            isValid = false;
        }

        // Check Year
        const year = document.querySelector('input[name="Year"]');
        if (year && (!year.value || year.value < 1900 || year.value > 2100)) {
            errors.push('Please enter a valid year');
            isValid = false;
        }

        // Validate SubEvents
        const subEventCards = document.querySelectorAll('.sub-event-card');
        subEventCards.forEach((card, index) => {
            const subEventTitle = card.querySelector('input[name*="Title"]');
            const subEventDay = card.querySelector('input[name*="Day"]');
            const subEventLocation = card.querySelector('input[name*="Location"]');

            if (subEventTitle && !subEventTitle.value.trim()) {
                errors.push(`Sub-Event #${index + 1}: Title is required`);
                isValid = false;
            }

            if (subEventDay && !subEventDay.value.trim()) {
                errors.push(`Sub-Event #${index + 1}: Day is required`);
                isValid = false;
            }

            if (subEventLocation && !subEventLocation.value.trim()) {
                errors.push(`Sub-Event #${index + 1}: Location is required`);
                isValid = false;
            }
        });

        if (!isValid) {
            // Display errors
            console.error('Form validation errors:', errors);
            alert('Please fix the following errors:\n\n' + errors.join('\n'));
        }

        return isValid;
    }

    // Export functions for external use if needed
    window.EventCreateManager = {
        addSubEvent: addSubEvent,
        updateSubEventNumbers: updateSubEventNumbers
    };

})();
