<template>
  <div class="chat-window">
    <!-- Message list -->
    <div class="message-list" ref="messageListRef">
      <div
        v-for="msg in messages"
        :key="msg.id"
        class="message-row"
        :class="msg.senderId === currentUserId ? 'sent' : 'received'"
      >
        <div class="bubble">
          <p class="content">{{ msg.content }}</p>
          <span class="timestamp">{{ formatTime(msg.createdAt) }}</span>
        </div>
      </div>

      <p v-if="messages.length === 0 && !loading" class="empty-state">
        No messages yet. Say hello!
      </p>

      <p v-if="loading" class="empty-state">Loading messages…</p>
    </div>

    <!-- Connection status banner -->
    <div v-if="connectionState !== 'Connected'" class="status-banner">
      {{ statusText }}
    </div>

    <!-- Input bar -->
    <form class="input-bar" @submit.prevent="sendMessage">
      <input
        v-model="draft"
        type="text"
        placeholder="Type a message…"
        :disabled="connectionState !== 'Connected'"
        autocomplete="off"
        class="message-input"
      />
      <button
        type="submit"
        :disabled="!draft.trim() || connectionState !== 'Connected'"
        class="send-btn"
      >
        Send
      </button>
    </form>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted, onUnmounted, nextTick } from 'vue'
import * as signalR from '@microsoft/signalr'

const props = defineProps({
  matchId: {
    type: String,
    required: true,
  },
  currentUserId: {
    type: String,
    required: true,
  },
})

const messages = ref([])
const draft = ref('')
const loading = ref(false)
const connectionState = ref('Disconnected')
const messageListRef = ref(null)

let connection = null

const statusText = computed(() => {
  switch (connectionState.value) {
    case 'Connecting':    return 'Connecting…'
    case 'Reconnecting':  return 'Connection lost — reconnecting…'
    case 'Disconnected':  return 'Disconnected'
    default:              return ''
  }
})

function formatTime(iso) {
  return new Date(iso).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}

async function scrollToBottom() {
  await nextTick()
  const el = messageListRef.value
  if (el) el.scrollTop = el.scrollHeight
}

async function fetchHistory() {
  loading.value = true
  try {
    const res = await fetch(`/api/chat/${props.matchId}`, { credentials: 'include' })
    if (!res.ok) throw new Error(`HTTP ${res.status}`)
    messages.value = await res.json()
    await scrollToBottom()
  } catch (err) {
    console.error('[ChatWindow] Failed to fetch history:', err)
  } finally {
    loading.value = false
  }
}

function buildConnection() {
  return new signalR.HubConnectionBuilder()
    .withUrl('/hubs/chat', {
      withCredentials: true, // send Auth0 cookie
    })
    .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
    .configureLogging(signalR.LogLevel.Warning)
    .build()
}

async function startConnection() {
  connection = buildConnection()

  connection.on('ReceiveMessage', (msg) => {
    messages.value.push(msg)
    scrollToBottom()
  })

  connection.onreconnecting(() => {
    connectionState.value = 'Reconnecting'
  })

  connection.onreconnected(async () => {
    connectionState.value = 'Connected'
    // Re-join the group after reconnect — SignalR groups are connection-scoped
    await connection.invoke('JoinMatchChat', props.matchId)
  })

  connection.onclose(() => {
    connectionState.value = 'Disconnected'
  })

  connectionState.value = 'Connecting'
  try {
    await connection.start()
    connectionState.value = 'Connected'
    await connection.invoke('JoinMatchChat', props.matchId)
  } catch (err) {
    connectionState.value = 'Disconnected'
    console.error('[ChatWindow] SignalR connection failed:', err)
  }
}

async function stopConnection() {
  if (connection) {
    await connection.stop()
    connection = null
  }
}

async function sendMessage() {
  const content = draft.value.trim()
  if (!content || connectionState.value !== 'Connected') return

  draft.value = ''
  try {
    await connection.invoke('SendMessage', props.matchId, content)
  } catch (err) {
    console.error('[ChatWindow] SendMessage failed:', err)
    draft.value = content // restore draft so the user can retry
  }
}

onMounted(async () => {
  await fetchHistory()
  await startConnection()
})

onUnmounted(() => {
  stopConnection()
})

// Scroll to bottom whenever the messages array grows
watch(
  () => messages.value.length,
  () => scrollToBottom(),
)
</script>

<style scoped>
.chat-window {
  display: flex;
  flex-direction: column;
  height: 100%;
  background: #fff;
  border-radius: 0.75rem;
  overflow: hidden;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
}

/* ── Message list ── */
.message-list {
  flex: 1;
  overflow-y: auto;
  padding: 1rem;
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  scroll-behavior: smooth;
}

.message-row {
  display: flex;
}

.message-row.sent {
  justify-content: flex-end;
}

.message-row.received {
  justify-content: flex-start;
}

.bubble {
  max-width: 70%;
  padding: 0.5rem 0.75rem;
  border-radius: 1rem;
  line-height: 1.4;
}

.message-row.sent .bubble {
  background: #6366f1;
  color: #fff;
  border-bottom-right-radius: 0.25rem;
}

.message-row.received .bubble {
  background: #f3f4f6;
  color: #111;
  border-bottom-left-radius: 0.25rem;
}

.content {
  margin: 0;
  font-size: 0.9375rem;
  word-break: break-word;
}

.timestamp {
  display: block;
  font-size: 0.7rem;
  margin-top: 0.25rem;
  opacity: 0.65;
  text-align: right;
}

/* ── Status banner ── */
.status-banner {
  text-align: center;
  font-size: 0.8rem;
  padding: 0.35rem;
  background: #fef9c3;
  color: #854d0e;
}

/* ── Input bar ── */
.input-bar {
  display: flex;
  gap: 0.5rem;
  padding: 0.75rem;
  border-top: 1px solid #e5e7eb;
  background: #fafafa;
}

.message-input {
  flex: 1;
  padding: 0.5rem 0.75rem;
  border: 1px solid #d1d5db;
  border-radius: 9999px;
  font-size: 0.9375rem;
  outline: none;
  transition: border-color 0.15s;
}

.message-input:focus {
  border-color: #6366f1;
}

.message-input:disabled {
  background: #f3f4f6;
  cursor: not-allowed;
}

.send-btn {
  padding: 0.5rem 1.25rem;
  background: #6366f1;
  color: #fff;
  border: none;
  border-radius: 9999px;
  font-size: 0.9375rem;
  font-weight: 600;
  cursor: pointer;
  transition: background 0.15s;
}

.send-btn:hover:not(:disabled) {
  background: #4f46e5;
}

.send-btn:disabled {
  opacity: 0.45;
  cursor: not-allowed;
}

/* ── Empty / loading ── */
.empty-state {
  margin: auto;
  color: #9ca3af;
  font-size: 0.9rem;
}
</style>
