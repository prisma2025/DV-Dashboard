import { lazy, useEffect } from 'react'
import './App.module.css';
import { BrowserRouter as Router, Route, Routes, Navigate } from 'react-router-dom'
import { themeChange } from 'theme-change'
import checkAuth from './app/auth';
import initializeApp from './app/init';
import { ModalProvider } from './containers/ModalContext';

// Importing pages
const Layout = lazy(() => import('./containers/Layout'))
const Login = lazy(() => import('./pages/Login'))
const ForgotPassword = lazy(() => import('./pages/ForgotPassword'))
const ResetPassword = lazy(() => import('./pages/ResetPassword'))
const ConfirmEmail = lazy(() => import('./pages/ConfirmEmail'))

initializeApp()

const token = checkAuth()

function App() {

  useEffect(() => {
    // 👆 daisy UI themes initialization
    themeChange(false)
  }, [])

  return (
    <>
      <ModalProvider>
        <Router>
          <Routes>
            <Route path="/login" element={<Login />} />
            <Route path="/forgot-password" element={<ForgotPassword />} />
            <Route path="/reset-password" element={<ResetPassword />} />
            <Route path="/confirm-email" element={<ConfirmEmail />} />
            
            <Route path="/app/*" element={<Layout />} />

            <Route path="*" element={<Navigate to={token ? "/app/dashboard" : "/login"} replace />}/>

          </Routes>
        </Router>
      </ModalProvider>
    </>
  )
}

export default App
