<template>
  <div class="login-container">
    <h2>登入</h2>
    <form @submit.prevent="login">
      <div>
        <label for="username">帳號：</label>
        <input id="username" v-model="username" type="text" required />
      </div>
      <div>
        <label for="password">密碼：</label>
        <input id="password" v-model="password" type="password" required />
      </div>
      <button type="submit">登入</button>
    </form>
    <p v-if="error" class="error">{{ error }}</p>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';

const username = ref('');
const password = ref('');
const error = ref('');

function login() {
  if (username.value === 'user' && password.value === 'pass') {
    error.value = '';
    alert('登入成功！');
    // 這裡可以加入路由跳轉或其他邏輯
  } else {
    error.value = '帳號或密碼錯誤';
  }
}
</script>

<style scoped>
.login-container {
  max-width: 350px;
  margin: 60px auto;
  padding: 32px;
  border: 1px solid #ddd;
  border-radius: 8px;
  background: #fafafa;
}
.login-container h2 {
  text-align: center;
  margin-bottom: 24px;
}
.login-container form > div {
  margin-bottom: 16px;
}
.login-container label {
  display: block;
  margin-bottom: 6px;
}
.login-container input {
  width: 100%;
  padding: 8px;
  box-sizing: border-box;
}
.login-container button {
  width: 100%;
  padding: 10px;
  background: #42b983;
  color: #fff;
  border: none;
  border-radius: 4px;
  font-size: 16px;
}
.error {
  color: #e74c3c;
  text-align: center;
  margin-top: 12px;
}
</style>
