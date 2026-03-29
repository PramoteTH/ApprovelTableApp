import axios from 'axios'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? '/api'
})

export default {
  getAllTransactionApprove() {
    return api.get('/approve/get-all-transaction-approve')
  },
  UpdateTransactionApprove(data) {
    return api.patch('/approve/update-transaction-approve', data)
  }
}