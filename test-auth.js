// Test Script para verificar autenticación y citas
console.log('🔧 Iniciando pruebas de autenticación...');

// Test 1: Login
async function testLogin() {
  try {
    console.log('📋 Test 1: Login');
    const response = await fetch('http://localhost:7071/api/auth/login', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        email: "cliente@test.com",
        password: "cliente123"
      })
    });

    if (response.ok) {
      const loginData = await response.json();
      console.log('✅ Login exitoso:', loginData);
      return loginData.Token;
    } else {
      const errorText = await response.text();
      console.error('❌ Error en login:', errorText);
      return null;
    }
  } catch (error) {
    console.error('💥 Excepción en login:', error);
    return null;
  }
}

// Test 2: Verificar perfil con token
async function testProfile(token) {
  try {
    console.log('📋 Test 2: Verificar perfil');
    const response = await fetch('http://localhost:7071/api/auth/profile', {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      }
    });

    if (response.ok) {
      const profileData = await response.json();
      console.log('✅ Perfil obtenido:', profileData);
      return profileData;
    } else {
      const errorText = await response.text();
      console.error('❌ Error obteniendo perfil:', errorText);
      return null;
    }
  } catch (error) {
    console.error('💥 Excepción obteniendo perfil:', error);
    return null;
  }
}

// Test 3: Obtener citas del usuario
async function testUserAppointments(userId) {
  try {
    console.log('📋 Test 3: Obtener citas del usuario');
    const response = await fetch(`http://localhost:7071/api/GetUserAppointments?userId=${userId}`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
      }
    });

    if (response.ok) {
      const appointmentsData = await response.json();
      console.log('✅ Citas obtenidas:', appointmentsData);
      return appointmentsData;
    } else {
      const errorText = await response.text();
      console.error('❌ Error obteniendo citas:', errorText);
      return null;
    }
  } catch (error) {
    console.error('💥 Excepción obteniendo citas:', error);
    return null;
  }
}

// Ejecutar todas las pruebas
async function runAllTests() {
  console.log('🚀 Ejecutando todas las pruebas...');
  
  const token = await testLogin();
  if (!token) {
    console.error('❌ No se pudo obtener token, deteniendo pruebas');
    return;
  }

  const profile = await testProfile(token);
  if (!profile) {
    console.error('❌ No se pudo obtener perfil, deteniendo pruebas');
    return;
  }

  const appointments = await testUserAppointments(profile.Id);
  
  console.log('🎉 Pruebas completadas');
}

runAllTests();
