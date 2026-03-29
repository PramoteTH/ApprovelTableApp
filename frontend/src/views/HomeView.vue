<template>
  <div class="page">
    <header class="header">
      <span class="header-title">IT 03-1</span>
    </header>

    <div class="action-bar">
      <button class="btn btn-approve" @click="approveSelected">อนุมัติ</button>
      <button class="btn btn-reject" @click="rejectSelected">ไม่อนุมัติ</button>
    </div>

    <div class="table-wrapper">
      <table class="data-table">
        <thead>
          <tr>
            <th class="col-check">
              <input type="checkbox" v-model="selectAll" @change="toggleAll" />
            </th>
            <th>รายการ</th>
            <th>เหตุผล</th>
            <th>สถานะเอกสาร</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="loading">
            <td colspan="4" class="state-cell">⏳ กำลังโหลดข้อมูล...</td>
          </tr>
          <tr v-else-if="items.length === 0">
            <td colspan="4" class="state-cell">ไม่มีข้อมูล</td>
          </tr>
          <template v-else>
            <tr
              v-for="item in items"
              :key="item.id"
              :class="['row', rowClass(item.approveStatus.name)]"
            >
              <td class="col-check">
                <input
                  type="checkbox"
                  v-model="selectedIds"
                  :value="item.id"
                  :disabled="item.approveStatus.name !== 'รออนุมัติ'"
                />
              </td>
              <td>{{ item.detail }}</td>
              <td>{{ item.remark }}</td>
              <td>
                <span :class="['status-badge', statusClass(item.approveStatus.name)]">
                  {{ item.approveStatus.name }}
                </span>
              </td>
            </tr>
          </template>
        </tbody>
      </table>
    </div>

    <div v-if="showApproveModal" class="modal-overlay" @click.self="closeModals">
      <div class="modal">
        <div class="modal-header approve-header">ยืนยันการอนุมัติ</div>
        <div class="modal-body">
          <div class="modal-field">
            <label>เหตุผล :</label>
            <textarea v-model="modalReason" rows="4" placeholder="ระบุเหตุผล (ถ้ามี)"></textarea>
          </div>
        </div>
        <div class="modal-footer">
          <button class="btn btn-approve" @click="confirmApprove">อนุมัติ</button>
          <button class="btn btn-cancel" @click="closeModals">ยกเลิก</button>
        </div>
      </div>
    </div>

    <div v-if="showRejectModal" class="modal-overlay" @click.self="closeModals">
      <div class="modal">
        <div class="modal-header reject-header">ยืนยันการไม่อนุมัติ</div>
        <div class="modal-body">
          <div class="modal-field">
            <label>เหตุผล :</label>
            <textarea v-model="modalReason" rows="4" placeholder="ระบุเหตุผล (ถ้ามี)"></textarea>
          </div>
        </div>
        <div class="modal-footer">
          <button class="btn btn-approve" @click="confirmReject">ไม่อนุมัติ</button>
          <button class="btn btn-cancel" @click="closeModals">ยกเลิก</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, reactive } from 'vue'
import api from '../services/api'

const items            = ref([])
const loading          = ref(false)
const selectedIds      = ref([])
const selectAll        = ref(false)
const showApproveModal = ref(false)
const showRejectModal  = ref(false)
const modalReason      = ref('')
const updateRequest = reactive({
  approveTransactionIds: [],
  remark: '',
  status: ''
})

const pendingItems = computed(() =>
  items.value.filter(i => i.approveStatus.name === 'รออนุมัติ')
)

onMounted(() => {
  loadItems()
})

async function loadItems() {
  loading.value = true
  try {
    const res = await api.getAllTransactionApprove()
    items.value = res.data
  } catch (err) {
    console.error('โหลดข้อมูลไม่สำเร็จ', err)
  } finally {
    loading.value = false
  }
}

async function UpdateStatusTransaction(status) {
    loading.value = true
    try {
        updateRequest.approveTransactionIds = selectedIds.value
        updateRequest.remark = modalReason.value 
        updateRequest.status = status 
        const res = await api.UpdateTransactionApprove(updateRequest)
        await loadItems()
        selectedIds.value = []
        selectAll.value = false
        closeModals()
    } catch (err) {
        console.error('Update สถานะไม่สำเร็จ', err)
    } finally {
        loading.value = false
    }
}

function toggleAll() {
  selectedIds.value = selectAll.value
    ? pendingItems.value.map(i => i.id)
    : []
}

function statusClass(status) {
  if (status === 'อนุมัติ')   return 'status-approved'
  if (status === 'ไม่อนุมัติ') return 'status-rejected'
  return 'status-pending'
}

function rowClass(status) {
  if (status === 'อนุมัติ')   return 'row-approved'
  if (status === 'ไม่อนุมัติ') return 'row-rejected'
  return ''
}

function approveSelected() {
  if (selectedIds.value.length === 0) return alert('กรุณาเลือกรายการก่อน')
  modalReason.value = ''
  showApproveModal.value = true
}

function rejectSelected() {
  if (selectedIds.value.length === 0) return alert('กรุณาเลือกรายการก่อน')
  modalReason.value = ''
  showRejectModal.value = true
}

function confirmApprove() {
  items.value.forEach(item => {
    if (selectedIds.value.includes(item.id)) {
      UpdateStatusTransaction(2);
    }
  })
  resetSelection()
  closeModals()
}

function confirmReject() {
  items.value.forEach(item => {
    if (selectedIds.value.includes(item.id)) {
      UpdateStatusTransaction(3);
    }
  })
  resetSelection()
  closeModals()
}

function closeModals() {
  showApproveModal.value = false
  showRejectModal.value  = false
  modalReason.value      = ''
}

function resetSelection() {
  selectedIds.value = []
  selectAll.value   = false
}
</script>

<style scoped>
* {
  box-sizing: border-box;
  font-family: 'Sarabun', 'Segoe UI', sans-serif;
}

.page {
  min-height: 100vh;
  background: #1a1a2e;
  padding: 0;
}

/* Header */
.header {
  background: #2e7d32;
  color: #fff;
  text-align: center;
  padding: 10px 20px;
  font-size: 16px;
  font-weight: 600;
  letter-spacing: 1px;
  border-bottom: 3px solid #1b5e20;
}

/* Action Bar */
.action-bar {
  display: flex;
  gap: 8px;
  padding: 10px 16px;
  background: #23233a;
}

/* Buttons */
.btn {
  padding: 6px 18px;
  border: none;
  border-radius: 4px;
  font-size: 13px;
  font-weight: 600;
  cursor: pointer;
  font-family: inherit;
  transition: opacity 0.2s;
}
.btn:hover   { opacity: 0.85; }
.btn-approve { background: #074290; color: #fff; }
.btn-reject  { background: #c62828; color: #fff; }
.btn-cancel  { background: #b71c1c; color: #fff; }

/* Table */
.table-wrapper {
  padding: 0 16px 16px;
  background: #23233a;
}

.data-table {
  width: 100%;
  border-collapse: collapse;
  background: #fff;
  font-size: 13px;
}

.data-table thead tr              { background: #4a90d9; color: #fff; }
.data-table thead th              { padding: 8px 10px; text-align: center; font-weight: 600; border: 1px solid #3a7bc8; }
.data-table tbody td              { padding: 7px 10px; border: 1px solid #dde3ea; text-align: center; color: #333; }
.data-table tbody tr:nth-child(even) { background: #f4f6f8; }
.data-table tbody tr:nth-child(odd)  { background: #ffffff; }

.row-approved td { background: #e8f5e9 !important; }
.row-rejected td { background: #fce4ec !important; }
.col-check       { width: 44px; }

.state-cell { text-align: center; padding: 20px; color: #999; font-size: 13px; }

.status-badge    { display: inline-block; padding: 2px 10px; border-radius: 3px; font-size: 12px; font-weight: 600; }
.status-approved { background: #c8e6c9; color: #1b5e20; }
.status-rejected { background: #ffcdd2; color: #b71c1c; }
.status-pending  { background: #fff9c4; color: #f57f17; }

input[type="checkbox"]          { width: 15px; height: 15px; cursor: pointer; accent-color: #2e7d32; }
input[type="checkbox"]:disabled { cursor: not-allowed; opacity: 0.4; }

.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}

.modal {
  background: #fff;
  border-radius: 6px;
  min-width: 380px;
  max-width: 480px;
  width: 90%;
  box-shadow: 0 8px 32px rgba(0,0,0,0.3);
  overflow: hidden;
}

.modal-header   { padding: 12px 18px; font-size: 15px; font-weight: 700; color: #fff; }
.approve-header { background: #4a90d9; }
.reject-header  { background: #4a90d9; }
.modal-body     { padding: 20px 18px; }

.modal-field       { display: flex; align-items: flex-start; gap: 10px; }
.modal-field label { min-width: 60px; padding-top: 6px; font-size: 13px; font-weight: 600; color: #333; }

.modal-field textarea {
  flex: 1;
  border: 1px solid #ccc;
  border-radius: 4px;
  padding: 8px;
  font-size: 13px;
  font-family: inherit;
  resize: vertical;
  outline: none;
  transition: border-color 0.2s;
}
.modal-field textarea:focus { border-color: #4a90d9; }

.modal-footer {
  display: flex;
  justify-content: flex-end;
  gap: 8px;
  padding: 12px 18px;
  border-top: 1px solid #eee;
}
</style>