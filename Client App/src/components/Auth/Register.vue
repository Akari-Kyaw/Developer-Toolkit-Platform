<template>
  <div class="container">
    <h2>Register</h2>

    <label for="username">Username</label>
    <input id="username" v-model="username" placeholder="Username" />

    <label for="email">Email</label>
    <input id="email" v-model="email" type="email" placeholder="Email" />

    <label for="password">Password</label>
    <input id="password" v-model="password" type="password" placeholder="Password" />

    <button @click="register">Register</button>

    <p>
      Already have an account?
      <router-link to="/login">Login</router-link>
    </p>
  </div>
</template>

<script setup>
import { ref } from "vue"
import { useRouter } from "vue-router"

const username = ref("")
const email = ref("")
const password = ref("")
const router = useRouter()

const register = async () => {
  try {
    const res = await fetch("http://localhost:5292/api/Auth/register", {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        username: username.value,
        email: email.value,
        password: password.value
      })
    })

    const data = await res.json()

    if (res.ok) {
      alert(data.message || "Registration successful")
      router.push("/login")
      return
    }

    alert(data.message || "Registration failed")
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
  border-radius: 8px;
}

p {
  color: #334155;
}

a {
  color: #2563eb;
  text-decoration: underline;
}
</style>