const API_BASE = '/api/issues';
let currentIssueId = null;

// ==================== Issue CRUD ====================

// 讀取所有 Issues
function loadIssues() {
    $.ajax({
        url: API_BASE,
        method: 'GET',
        success: function(data) {
            renderIssues(data);
        },
        error: function(err) {
            alert('載入失敗: ' + err.statusText);
        }
    });
}

// 渲染 Issue 列表
function renderIssues(issues) {
    const tbody = $('#issueTableBody');
    tbody.empty();

    // 篩選
    const category = $('#filterCategory').val();
    const status = $('#filterStatus').val();
    const priority = $('#filterPriority').val();

    let filtered = issues;
    if (category !== '') filtered = filtered.filter(i => i.category == category);
    if (status !== '') filtered = filtered.filter(i => i.status == status);
    if (priority !== '') filtered = filtered.filter(i => i.priority == priority);

    filtered.forEach(issue => {
        const row = `
            <tr>
                <td>${issue.id}</td>
                <td><a href="#" onclick="viewIssue(${issue.id})">${escapeHtml(issue.title)}</a></td>
                <td><span class="badge ${issue.category === 0 ? 'badge-frontend' : 'badge-backend'}">${issue.categoryName}</span></td>
                <td><span class="badge ${getStatusClass(issue.status)}">${issue.statusName}</span></td>
                <td><span class="badge ${getPriorityClass(issue.priority)}">${issue.priorityName}</span></td>
                <td>${issue.assignedTo || '-'}</td>
                <td><span class="badge bg-secondary">${issue.commentCount}</span></td>
                <td>${formatDate(issue.createdAt)}</td>
                <td>
                    <button class="btn btn-sm btn-warning" onclick="editIssue(${issue.id})"><i class="bi bi-pencil"></i></button>
                    <button class="btn btn-sm btn-danger" onclick="deleteIssue(${issue.id})"><i class="bi bi-trash"></i></button>
                </td>
            </tr>
        `;
        tbody.append(row);
    });
}

// 開啟新增 Modal
function openNewIssueModal() {
    $('#issueModalTitle').text('新增 Issue');
    $('#issueId').val('');
    $('#issueForm')[0].reset();
    $('#issueModal').modal('show');
}

// 開啟編輯 Modal
function editIssue(id) {
    $.ajax({
        url: `${API_BASE}/${id}`,
        method: 'GET',
        success: function(issue) {
            $('#issueModalTitle').text('編輯 Issue');
            $('#issueId').val(issue.id);
            $('#issueTitle').val(issue.title);
            $('#issueDescription').val(issue.description);
            $('#issueCategory').val(issue.category);
            $('#issueStatus').val(issue.status);
            $('#issuePriority').val(issue.priority);
            $('#issueAssignedTo').val(issue.assignedTo);
            $('#issueModal').modal('show');
        },
        error: function(err) {
            alert('取得失敗: ' + err.statusText);
        }
    });
}

// 儲存 Issue (新增或更新)
function saveIssue() {
    const id = $('#issueId').val();
    const data = {
        title: $('#issueTitle').val(),
        description: $('#issueDescription').val(),
        category: parseInt($('#issueCategory').val()),
        status: parseInt($('#issueStatus').val()),
        priority: parseInt($('#issuePriority').val()),
        assignedTo: $('#issueAssignedTo').val() || null
    };

    if (!data.title) {
        alert('請輸入標題');
        return;
    }

    const method = id ? 'PUT' : 'POST';
    const url = id ? `${API_BASE}/${id}` : API_BASE;

    $.ajax({
        url: url,
        method: method,
        contentType: 'application/json',
        data: JSON.stringify(data),
        success: function() {
            $('#issueModal').modal('hide');
            loadIssues();
        },
        error: function(err) {
            alert('儲存失敗: ' + err.statusText);
        }
    });
}

// 刪除 Issue
function deleteIssue(id) {
    if (!confirm('確定要刪除這個 Issue 嗎？')) return;

    $.ajax({
        url: `${API_BASE}/${id}`,
        method: 'DELETE',
        success: function() {
            loadIssues();
        },
        error: function(err) {
            alert('刪除失敗: ' + err.statusText);
        }
    });
}

// ==================== Issue Detail & Comments ====================

// 查看 Issue 详情
function viewIssue(id) {
    currentIssueId = id;
    $.ajax({
        url: `${API_BASE}/${id}`,
        method: 'GET',
        success: function(issue) {
            $('#detailModalTitle').text(`#${issue.id} - ${issue.title}`);
            $('#detailContent').html(`
                <div class="row">
                    <div class="col-md-6">
                        <p><strong>分類：</strong><span class="badge ${issue.category === 0 ? 'badge-frontend' : 'badge-backend'}">${issue.categoryName}</span></p>
                        <p><strong>狀態：</strong><span class="badge ${getStatusClass(issue.status)}">${issue.statusName}</span></p>
                        <p><strong>優先權：</strong><span class="badge ${getPriorityClass(issue.priority)}">${issue.priorityName}</span></p>
                    </div>
                    <div class="col-md-6">
                        <p><strong>指派給：</strong>${issue.assignedTo || '-'}</p>
                        <p><strong>建立時間：</strong>${formatDate(issue.createdAt)}</p>
                        <p><strong>更新時間：</strong>${formatDate(issue.updatedAt)}</p>
                    </div>
                </div>
                <div class="mt-3">
                    <strong>描述：</strong>
                    <p class="mt-2">${escapeHtml(issue.description) || '無'}</p>
                </div>
            `);
            loadComments(id);
            $('#detailModal').modal('show');
        },
        error: function(err) {
            alert('取得失敗: ' + err.statusText);
        }
    });
}

// 讀取留言
function loadComments(issueId) {
    $.ajax({
        url: `${API_BASE}/${issueId}/comments`,
        method: 'GET',
        success: function(comments) {
            const list = $('#commentsList');
            list.empty();
            if (comments.length === 0) {
                list.html('<p class="text-muted">尚無留言</p>');
                return;
            }
            comments.forEach(c => {
                const item = `
                    <div class="card mb-2">
                        <div class="card-body py-2">
                            <small class="text-muted">${c.createdBy || '匿名'} - ${formatDate(c.createdAt)}</small>
                            <p class="mb-0">${escapeHtml(c.comment)}</p>
                        </div>
                    </div>
                `;
                list.append(item);
            });
        },
        error: function(err) {
            console.error('載入留言失敗', err);
        }
    });
}

// 新增留言
function addComment() {
    const comment = $('#newComment').val().trim();
    if (!comment) {
        alert('請輸入留言');
        return;
    }

    $.ajax({
        url: `${API_BASE}/${currentIssueId}/comments`,
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            comment: comment,
            createdBy: 'User' // TODO: 可改成登入的使用者名稱
        }),
        success: function() {
            $('#newComment').val('');
            loadComments(currentIssueId);
            loadIssues(); // 更新留言數
        },
        error: function(err) {
            alert('新增留言失敗: ' + err.statusText);
        }
    });
}

// ==================== Utilities ====================

function getStatusClass(status) {
    switch(status) {
        case 0: return 'badge-open';
        case 1: return 'badge-inprogress';
        case 2: return 'badge-closed';
        default: return 'bg-secondary';
    }
}

function getPriorityClass(priority) {
    switch(priority) {
        case 0: return 'badge-low';
        case 1: return 'badge-medium';
        case 2: return 'badge-high';
        default: return 'bg-secondary';
    }
}

function formatDate(dateStr) {
    const d = new Date(dateStr);
    return d.toLocaleString('zh-TW');
}

function escapeHtml(text) {
    if (!text) return '';
    return text
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#039;')
        .replace(/\n/g, '<br>');
}

// ==================== Init ====================

$(document).ready(function() {
    loadIssues();

    // 篩選變更時重新渲染
    $('#filterCategory, #filterStatus, #filterPriority').change(function() {
        loadIssues();
    });
});