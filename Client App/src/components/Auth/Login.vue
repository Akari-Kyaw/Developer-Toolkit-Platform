<template>
  <div class="container">
    <h2>Login</h2>

    <label for="email">Email</label>
    <input id="email" v-model.trim="email" type="email" placeholder="Email" />

    <label for="password">Password</label>
    <input id="password" v-model="password" type="password" placeholder="Password" />

    <button @click="login">Login</button>

    <p>
      Don't have an account?
      <router-link to="/register">Register</router-link>
    </p>
  </div>
</template>

<script setup>
import { ref } from "vue"
import { useRouter } from "vue-router"

const email = ref("")
const password = ref("")
const router = useRouter()

const login = async () => {
  try {
    const res = await fetch("http://localhost:5292/api/Auth/login", {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        email: email.value,
        password: password.value
      })
    })

    const data = await res.json()

    if (res.ok) {
      localStorage.setItem('authUser', data.username || email.value)
      // alert(data.message || "Login successful")
      router.push("/json-format")
      return
    }

    alert(data.message || "Login failed")
  } catch {
    alert("Unable to reach server. Please try again.")
  }
}
</script>

<style scoped>
.container {
  width: 300px;
  margin: 100px auto;
  display: flex;
  flex-direction: column;
  gap: 10px;
  background: #ffffff;
  border: 1px solid #d1d5db;
  border-radius: 12px;
  padding: 20px;
}

h2 {
  color: #0f172a;
}

label {
  color: #334155;
  font-size: 14px;
}

input {
  padding: 8px;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  background: #ffffff;
  color: #0f172a;
}

input::placeholder {
  color: #64748b;
}

button {
  padding: 10px;
  background: #3498db;
  border: none;
  color: white;
  cursor: pointer;
}
</style>