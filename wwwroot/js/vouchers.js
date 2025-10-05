/**
 * 抵用券管理模組
 * 負責處理會員抵用券的載入、兌換、發放等功能
 */

// ==================== 全域變數 ====================
let currentMemberVouchers = []; // 當前會員的抵用券
let availableTemplates = []; // 可用的抵用券範本

// ==================== 初始化 ====================
/**
 * 初始化抵用券模組
 * 在頁面載入時調用
 * @param {Object} member - 會員物件（可選）
 */
function initVouchers(member) {
    console.log('抵用券模組已初始化');
    loadAvailableVoucherTemplates(member);
}

// ==================== 資料載入 ====================

/**
 * 載入會員的抵用券
 * @param {string} memberIdentifier - 會員識別碼 (電話或會員代碼)
 */
function loadMemberVouchers(memberIdentifier) {
    if (!memberIdentifier) {
        console.warn('會員識別碼為空，無法載入抵用券');
        return;
    }

    $.ajax({
        url: '/Home/GetMemberVouchers',
        type: 'GET',
        data: { memberIdentifier: memberIdentifier },
        success: function(response) {
            if (response.success && response.data) {
                currentMemberVouchers = response.data;
                displayMemberVouchers(response.data);
                updateVoucherStatistics(response.data);
            } else {
                $('#memberVouchersList').html(`
                    <div style="text-align: center; color: #999; padding: 40px;">
                        <div style="font-size: 48px; margin-bottom: 10px;">📭</div>
                        <div>${response.message || '此會員尚無抵用券'}</div>
                    </div>
                `);
                updateVoucherStatistics([]);
            }
        },
        error: function(xhr, status, error) {
            console.error('載入會員抵用券失敗:', error);
            showAlert('載入抵用券時發生錯誤', 'danger');
            $('#memberVouchersList').html(`
                <div style="text-align: center; color: #dc2626; padding: 40px;">
                    <div style="font-size: 48px; margin-bottom: 10px;">⚠️</div>
                    <div>載入失敗，請稍後再試</div>
                </div>
            `);
        }
    });
}

/**
 * 載入可兌換的抵用券範本
 * @param {Object} member - 會員物件（可選，用於判斷是否能兌換）
 */
function loadAvailableVoucherTemplates(member) {
    $.ajax({
        url: '/Home/GetActiveVoucherTemplates',
        type: 'GET',
        success: function(response) {
            if (response.success && response.data) {
                availableTemplates = response.data;
                displayExchangeVouchers(response.data, member);
                populateIssueVoucherDropdown(response.data);
            } else {
                $('#exchangeVouchersList').html(`
                    <div style="text-align: center; color: #999; padding: 40px;">
                        <div style="font-size: 48px; margin-bottom: 10px;">📦</div>
                        <div>目前沒有可兌換的抵用券</div>
                    </div>
                `);
            }
        },
        error: function(xhr, status, error) {
            console.error('載入抵用券範本失敗:', error);
            $('#exchangeVouchersList').html(`
                <div style="text-align: center; color: #dc2626; padding: 40px;">
                    <div style="font-size: 48px; margin-bottom: 10px;">⚠️</div>
                    <div>載入失敗</div>
                </div>
            `);
        }
    });
}

// ==================== 畫面顯示 ====================

/**
 * 顯示會員抵用券列表
 * @param {Array} vouchers - 抵用券陣列
 */
function displayMemberVouchers(vouchers) {
    console.log('displayMemberVouchers 被呼叫, 抵用券數量:', vouchers?.length);

    if (!vouchers || vouchers.length === 0) {
        $('#memberVouchersList').html(`
            <div style="text-align: center; color: #999; padding: 40px;">
                <div style="font-size: 48px; margin-bottom: 10px;">📭</div>
                <div>此會員尚無抵用券</div>
                <div style="font-size: 14px; color: #aaa; margin-top: 10px;">可透過點數兌換或手動發放</div>
            </div>
        `);
        return;
    }

    let html = '';
    vouchers.forEach(voucher => {
        console.log('抵用券:', voucher.VoucherNumber, 'Status:', voucher.Status, 'Status類型:', typeof voucher.Status);
        const cardClass = getVoucherCardClass(voucher);
        const icon = getVoucherIcon(voucher.VoucherType);

        html += `
            <div class="voucher-card ${cardClass}">
                <div class="voucher-header">
                    <div class="voucher-icon">${icon}</div>
                    <div class="voucher-status">${voucher.StatusText}</div>
                </div>
                <div class="voucher-value">${voucher.DiscountDisplay}</div>
                <div class="voucher-name">${voucher.VoucherName}</div>
                <div class="voucher-details">
                    <div>${voucher.MinimumSpend ? '💳 滿 $' + voucher.MinimumSpend : '💳 無限制'}</div>
                    <div>${voucher.ExpiryDateText ? '📅 ' + voucher.ExpiryDateText : '📅 無期限'}</div>
                </div>
                <div class="voucher-number">券號: ${voucher.VoucherNumber}</div>
                ${voucher.Status === 1 ? `
                    <div style="margin-top: 12px; display: flex; gap: 8px;">
                        <button class="btn btn-sm btn-success" style="flex: 1; background: rgba(76,175,80,0.9); color: white; border: none;"
                                onclick="useVoucher(${voucher.Id})">
                            ✅ 使用
                        </button>
                        <button class="btn btn-sm btn-danger" style="flex: 1; background: rgba(244,67,54,0.9); color: white; border: none;"
                                onclick="voidVoucher(${voucher.Id})">
                            🗑️ 作廢
                        </button>
                    </div>
                ` : ''}
            </div>
        `;
    });

    $('#memberVouchersList').html(html);
}

/**
 * 顯示可兌換抵用券
 * @param {Array} templates - 抵用券範本陣列
 * @param {Object} member - 會員物件（可選）
 */
function displayExchangeVouchers(templates, member) {
    if (!templates || templates.length === 0) {
        $('#exchangeVouchersList').html(`
            <div style="text-align: center; color: #999; padding: 40px;">
                <div style="font-size: 48px; margin-bottom: 10px;">📦</div>
                <div>目前沒有可兌換的抵用券</div>
            </div>
        `);
        return;
    }

    // 如果沒有傳入 member，嘗試從 window 讀取
    if (!member && typeof window !== 'undefined' && window.currentMember) {
        member = window.currentMember;
    }

    let html = '';
    templates.forEach(template => {
        const icon = getVoucherIcon(template.VoucherType);
        const canExchange = member && member.CurrentPoints >= (template.PointsCost || 0);
        const btnDisabled = !canExchange ? 'disabled' : '';
        const btnText = !member ? '請先查詢會員' :
                       !canExchange ? '點數不足' : '立即兌換';

        html += `
            <div class="exchange-card">
                <div class="exchange-header">
                    <div class="exchange-icon">${icon}</div>
                    <div class="points-cost">${template.PointsCost || 0} 點</div>
                </div>
                <div class="exchange-name">${template.VoucherName}</div>
                <div class="exchange-value">${template.DiscountDisplay}</div>
                <div class="exchange-desc">${template.Description || ''}</div>
                <div class="exchange-info">
                    <span>⏰ 有效期 ${template.ValidityDays ? template.ValidityDays + '天' : '永久'}</span>
                    <span>📋 ${template.CanCombine ? '可併用' : '限單次使用'}</span>
                </div>
                <button class="btn btn-primary" ${btnDisabled}
                        onclick="exchangeVoucher(${template.Id})">
                    ${btnText}
                </button>
            </div>
        `;
    });

    $('#exchangeVouchersList').html(html);
}

/**
 * 填充手動發放下拉選單
 * @param {Array} templates - 抵用券範本陣列
 */
function populateIssueVoucherDropdown(templates) {
    let options = '<option value="">請選擇...</option>';

    if (templates && templates.length > 0) {
        templates.forEach(template => {
            options += `<option value="${template.Id}">${template.VoucherName} (${template.DiscountDisplay})</option>`;
        });
    }

    $('#issueVoucherTemplate').html(options);
}

/**
 * 更新抵用券統計
 * @param {Array} vouchers - 抵用券陣列
 */
function updateVoucherStatistics(vouchers) {
    if (!vouchers) {
        $('#availableVouchersCount').text('0');
        $('#usedVouchersCount').text('0');
        $('#expiredVouchersCount').text('0');
        return;
    }

    const available = vouchers.filter(v => v.Status === 1).length; // 可用
    const used = vouchers.filter(v => v.Status === 2).length; // 已使用
    const expired = vouchers.filter(v => v.Status === 3).length; // 已過期

    $('#availableVouchersCount').text(available);
    $('#usedVouchersCount').text(used);
    $('#expiredVouchersCount').text(expired);
}

// ==================== 輔助函數 ====================
// 注意：exchangeVoucher, issueVoucherToMember, voidVoucher 等操作函數
// 已移至 Points.cshtml 中，因為它們需要存取該頁面的 currentMember 變數

// ==================== 輔助函數 ====================

/**
 * 取得抵用券卡片的 CSS class
 * @param {object} voucher - 抵用券物件
 * @returns {string} CSS class 名稱
 */
function getVoucherCardClass(voucher) {
    // 已過期
    if (voucher.Status === 3) {
        return 'expired';
    }

    // 即將過期 (7天內)
    if (voucher.IsExpiringSoon) {
        return 'expiring-soon';
    }

    // 根據類型設定顏色
    switch (voucher.VoucherType) {
        case 1: // 金額券
            return 'amount-voucher';
        case 2: // 折扣券
            return 'discount-voucher';
        case 3: // 商品券
            return 'free-voucher';
        default:
            return '';
    }
}

/**
 * 取得抵用券圖示
 * @param {number} voucherType - 抵用券類型
 * @returns {string} 圖示 emoji
 */
function getVoucherIcon(voucherType) {
    switch (voucherType) {
        case 1: // 金額券
            return '💰';
        case 2: // 折扣券
            return '🎉';
        case 3: // 商品券
            return '🎁';
        default:
            return '🎫';
    }
}

/**
 * 重置抵用券相關資料
 */
function resetVouchersData() {
    currentMemberVouchers = [];
    $('#memberVouchersList').html(`
        <div style="text-align: center; color: #999; padding: 40px;">
            請先查詢會員
        </div>
    `);
    updateVoucherStatistics([]);
}

// ==================== 模組導出 ====================
// 如果使用模組化，可以導出這些函數
if (typeof module !== 'undefined' && module.exports) {
    module.exports = {
        initVouchers,
        loadMemberVouchers,
        loadAvailableVoucherTemplates,
        exchangeVoucher,
        issueVoucherToMember,
        voidVoucher,
        resetVouchersData
    };
}
