<template>
  <header>
    <nav class="navbar navbar-expand-sm bg-light navbar-dark">
        <ul class="navbar-nav">
          <li class="nav-item m-1">
            <router-link class="btn btn-light btn-outline-primary" to="/project">
              Проекты
            </router-link>
          </li>
          <li class="nav-item m-1">
            <router-link class="btn btn-light btn-outline-primary" to="/employee">
              Работники
            </router-link>
          </li>
        </ul>
    </nav>
  </header>
  <main>
    <router-view />
  </main>
  
</template>
