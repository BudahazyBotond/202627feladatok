<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Table;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

#[Table(name:"accounts")]
#[Fillable(['type','name','client_id'])]
class Account extends Model
{
    /** @use HasFactory<\Database\Factories\AccountFactory> */
    use HasFactory;
    function client():BelongsTo{
        return $this->belongsTo(Client::class,"client_id","id");
    }
    function sentTransactions():HasMany{
        return $this->hasMany(Transaction::class,"sender_account_id","id");
    }
    function recivedTransactions():HasMany{
        return $this->hasMany(Transaction::class,"recipient_account_id","id");
    }
}
