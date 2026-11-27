<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Table;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

#[Table(name:"transactions")]
class Transaction extends Model
{
    /** @use HasFactory<\Database\Factories\TransactionFactory> */
    use HasFactory;

    function senderAccount():BelongsTo{
        return $this->belongsTo(Account::class,"sender_account_id","id");
    }
    function recipientAccount():BelongsTo{
        return $this->belongsTo(Account::class,"recipient_account_id","id");
    }
}
