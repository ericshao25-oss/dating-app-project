<template>
  <div style="height: 100vh; display: flex; align-items: center; justify-content: center; padding: 1rem;">
    <ChatWindow
      v-if="config.matchId && config.currentUserId"
      :match-id="config.matchId"
      :current-user-id="config.currentUserId"
      style="width: 100%; max-width: 680px; height: 80vh;"
    />
    <p v-else style="color: #6b7280;">No match selected.</p>
  </div>
</template>

<script setup>
import ChatWindow from './components/ChatWindow.vue'

// The Razor Page injects a <script id="app-config"> tag with JSON.
// Falls back to empty strings so the component shows the "No match" message
// instead of crashing during `npm run dev` without a host page.
const raw = document.getElementById('app-config')?.textContent ?? '{}'
const config = JSON.parse(raw)
</script>
