import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { UserProvider } from './contexts/UserContext';
import Layout from './components/Layout';
import HomePage from './pages/HomePage';
import BookingPage from './pages/BookingPage';
import BusinessListPage from './pages/BusinessListPage';
import BusinessProfilePage from './pages/BusinessProfilePage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import MyAppointmentsPage from './pages/MyAppointmentsPage';
import AdminDashboardWrapper from './components/admin/AdminDashboardWrapper';
import './App.css';

const App: React.FC = () => {
  return (
    <UserProvider>
      <Router>
        <Routes>
          <Route 
            path="/" 
            element={
              <Layout>
                <HomePage />
              </Layout>
            } 
          />
          <Route 
            path="/businesses" 
            element={
              <Layout>
                <BusinessListPage />
              </Layout>
            } 
          />
          <Route 
            path="/business/:adminId" 
            element={
              <Layout>
                <BusinessProfilePage />
              </Layout>
            } 
          />
          <Route 
            path="/booking/:adminId" 
            element={
              <Layout>
                <BookingPage />
              </Layout>
            } 
          />
          <Route 
            path="/booking" 
            element={
              <Layout>
                <BookingPage />
              </Layout>
            } 
          />
          <Route 
            path="/login" 
            element={
              <Layout showAuthButtons={false}>
                <LoginPage />
              </Layout>
            } 
          />
          <Route 
            path="/register" 
            element={
              <Layout showAuthButtons={false}>
                <RegisterPage />
              </Layout>
            } 
          />
          <Route 
            path="/my-appointments" 
            element={
              <Layout>
                <MyAppointmentsPage />
              </Layout>
            } 
          />
          <Route 
            path="/heero-admin" 
            element={
              <Layout>
                <AdminDashboardWrapper />
              </Layout>
            } 
          />
        </Routes>
      </Router>
    </UserProvider>
  );
};

export default App;