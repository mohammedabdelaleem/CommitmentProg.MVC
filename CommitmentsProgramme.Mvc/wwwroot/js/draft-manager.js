// ============================================================
// DRAFT MANAGER - Handles autosave and draft recovery
// ============================================================

const DraftManager = {
  // ============================================================
  // Configuration
  // ============================================================

  DRAFT_KEY_PREFIX: 'dailyplan-draft-',
  AUTO_SAVE_DELAY: 1000, // 1 second after last change
  VERSION: '1.0',

  // ============================================================
  // Get Draft Key for current user and plan
  // ============================================================

  getDraftKey: function (planId, planDate) {
    const userId = this.getUserId();
    if (!userId) return null;

    if (planId && planId > 0) {
      return `${this.DRAFT_KEY_PREFIX}${userId}-${planId}`;
    } else if (planDate) {
      return `${this.DRAFT_KEY_PREFIX}${userId}-${planDate}`;
    }
    return null;
  },

  // ============================================================
  // Get Current User ID (from hidden field or session)
  // ============================================================

  getUserId: function () {
    // Try to get from hidden input
    const userIdInput = document.getElementById('userId');
    if (userIdInput) return userIdInput.value;

    // Try to get from meta tag
    const metaUserId = document.querySelector('meta[name="userId"]');
    if (metaUserId) return metaUserId.content;

    // Try to get from session storage
    return sessionStorage.getItem('userId') || null;
  },

  // ============================================================
  // Save Draft
  // ============================================================

  save: function (planId, planDate, data) {
    const key = this.getDraftKey(planId, planDate);
    if (!key) {
      console.warn('Cannot save draft: User ID not found');
      return false;
    }

    try {
      const draftData = {
        planId: planId || 0,
        planDate: planDate,
        data: data,
        timestamp: new Date().toISOString(),
        version: this.VERSION
      };

      localStorage.setItem(key, JSON.stringify(draftData));
      console.log('💾 Draft saved:', key, new Date().toLocaleTimeString());
      return true;
    } catch (e) {
      console.error('Failed to save draft:', e);
      return false;
    }
  },

  // ============================================================
  // Load Draft
  // ============================================================

  load: function (planId, planDate) {
    const key = this.getDraftKey(planId, planDate);
    if (!key) return null;

    try {
      const data = localStorage.getItem(key);
      if (!data) return null;

      return JSON.parse(data);
    } catch (e) {
      console.error('Failed to load draft:', e);
      return null;
    }
  },

  // ============================================================
  // Check if Draft Exists
  // ============================================================

  exists: function (planId, planDate) {
    const key = this.getDraftKey(planId, planDate);
    if (!key) return false;

    return localStorage.getItem(key) !== null;
  },

  // ============================================================
  // Delete Draft
  // ============================================================

  delete: function (planId, planDate) {
    const key = this.getDraftKey(planId, planDate);
    if (!key) return false;

    try {
      localStorage.removeItem(key);
      console.log('🗑️ Draft deleted:', key);
      return true;
    } catch (e) {
      console.error('Failed to delete draft:', e);
      return false;
    }
  },

  // ============================================================
  // Delete All Drafts for Current User
  // ============================================================

  deleteAll: function () {
    const userId = this.getUserId();
    if (!userId) return;

    const prefix = `${this.DRAFT_KEY_PREFIX}${userId}-`;
    const keysToRemove = [];

    for (let i = 0; i < localStorage.length; i++) {
      const key = localStorage.key(i);
      if (key && key.startsWith(prefix)) {
        keysToRemove.push(key);
      }
    }

    keysToRemove.forEach(key => localStorage.removeItem(key));
    console.log('🗑️ All drafts deleted for user:', userId);
  },

  // ============================================================
  // Get All Drafts for Current User
  // ============================================================

  getAll: function () {
    const userId = this.getUserId();
    if (!userId) return [];

    const prefix = `${this.DRAFT_KEY_PREFIX}${userId}-`;
    const drafts = [];

    for (let i = 0; i < localStorage.length; i++) {
      const key = localStorage.key(i);
      if (key && key.startsWith(prefix)) {
        try {
          const data = JSON.parse(localStorage.getItem(key));
          drafts.push({
            key: key,
            planId: data.planId,
            planDate: data.planDate,
            timestamp: data.timestamp,
            commitmentCount: data.data?.commitments?.length || 0
          });
        } catch (e) {
          // Skip invalid drafts
        }
      }
    }

    return drafts;
  },

  // ============================================================
  // Get Draft Timestamp
  // ============================================================

  getDraftTimestamp: function (planId, planDate) {
    const draft = this.load(planId, planDate);
    if (!draft) return null;
    return draft.timestamp;
  },

  // ============================================================
  // Check if Draft is Newer Than Server Data
  // ============================================================

  isDraftNewer: function (planId, planDate, serverTimestamp) {
    const draft = this.load(planId, planDate);
    if (!draft) return false;

    const draftTimestamp = new Date(draft.timestamp);
    const serverDate = new Date(serverTimestamp);

    return draftTimestamp > serverDate;
  },

  // ============================================================
  // Auto-save with debounce
  // ============================================================

  autoSave: function (planId, planDate, getDataFn) {
    // Clear any existing timeout
    if (this._autoSaveTimeout) {
      clearTimeout(this._autoSaveTimeout);
    }

    this._autoSaveTimeout = setTimeout(() => {
      const data = getDataFn();
      if (data) {
        this.save(planId, planDate, data);
      }
      this._autoSaveTimeout = null;
    }, this.AUTO_SAVE_DELAY);
  },

  // ============================================================
  // Check for unsaved changes before navigation
  // ============================================================

  setupNavigationWarning: function (planId, planDate, hasChangesFn) {
    // Handle beforeunload (page refresh, close)
    window.addEventListener('beforeunload', function (e) {
      if (hasChangesFn && hasChangesFn()) {
        e.preventDefault();
        e.returnValue = 'لديك تعديلات غير محفوظة. هل تريد مغادرة الصفحة؟';
        return e.returnValue;
      }
    });

    // Handle link clicks
    document.addEventListener('click', function (e) {
      const link = e.target.closest('a');
      if (!link) return;

      const href = link.getAttribute('href');
      if (!href || href.startsWith('#') || href.startsWith('javascript:')) return;

      // Check if it's a navigation within the same site
      if (href.startsWith('/') || href.startsWith(window.location.origin)) {
        if (hasChangesFn && hasChangesFn()) {
          e.preventDefault();

          // Show confirmation dialog
          if (confirm('لديك تعديلات غير محفوظة. هل تريد مغادرة الصفحة؟')) {
            window.location.href = href;
          }
        }
      }
    });
  }
};

// ============================================================
// EXPOSE GLOBALLY
// ============================================================

window.DraftManager = DraftManager;