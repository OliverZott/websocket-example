<script setup lang="ts">
import { ref } from 'vue'

const ws = ref<WebSocket | null>(null)
const connected = ref(false)
const message = ref('')
const messages = ref<string[]>([])

const connect = () => {
  ws.value = new WebSocket('ws://localhost:5134/ws')  // for AOT version of backend us port 5000
  
  ws.value.onopen = () => {
    connected.value = true
    messages.value.push('Connected')
  }

  ws.value.onmessage = (event) => {
    messages.value.push(event.data)
  }

  ws.value.onclose = () => {
    connected.value = false
    messages.value.push('Disconnected')
  }
}

const disconnect = () => {
  if (ws.value) {
    ws.value.close()
  }
}

const sendMessage = () => {
  if (ws.value && message.value) {
    ws.value.send(message.value)
    message.value = ''
  }
}
</script>

<template>
  <h1>WebSocket Example</h1>
  
  <button v-if="!connected" @click="connect">Connect</button>
  <button v-else @click="disconnect">Disconnect</button>
  
  <p>Status: {{ connected ? 'Connected' : 'Disconnected' }}</p>

  <div v-if="connected">
    <input 
      v-model="message" 
      @keyup.enter="sendMessage"
      placeholder="Type message..."
    />
    <button @click="sendMessage">Send</button>
  </div>

  <div>
    <h3>Messages:</h3>
    <ul>
      <li v-for="(msg, idx) in messages" :key="idx">{{ msg }}</li>
    </ul>
  </div>
</template>
